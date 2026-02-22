using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.DTOs;
using TaskApi.Entities;

namespace TaskApi.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<PagedResultDto<TaskItem>> GetPagedAsync(TaskQueryDto query, CancellationToken cancellationToken = default)
    {
        var q = _context.Tasks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.SearchTitle))
        {
            var title = query.SearchTitle.Trim();
            q = q.Where(t => t.Title.Contains(title));
        }

        if (query.Status.HasValue)
        {
            q = q.Where(t => t.Status == (TaskItemStatus)query.Status.Value);
        }

        if (query.DueDateFrom.HasValue)
        {
            q = q.Where(t => t.DueDate != null && t.DueDate >= query.DueDateFrom.Value);
        }

        if (query.DueDateTo.HasValue)
        {
            q = q.Where(t => t.DueDate != null && t.DueDate <= query.DueDateTo.Value);
        }

        var totalRecords = await q.CountAsync(cancellationToken);

        var items = await q
            .OrderByDescending(t => t.CreatedOn)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<TaskItem>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords
        };
    }

    public async Task<TaskItem> AddAsync(TaskItem entity, CancellationToken cancellationToken = default)
    {
        await _context.Tasks.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public void Update(TaskItem entity)
    {
        _context.Tasks.Update(entity);
    }

    public void Delete(TaskItem entity)
    {
        _context.Tasks.Remove(entity);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks.AnyAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<TaskItem?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<TaskSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var total = await _context.Tasks.CountAsync(cancellationToken);
        var pending = await _context.Tasks.CountAsync(t => t.Status == TaskItemStatus.Pending, cancellationToken);
        var inProgress = await _context.Tasks.CountAsync(t => t.Status == TaskItemStatus.InProgress, cancellationToken);
        var completed = await _context.Tasks.CountAsync(t => t.Status == TaskItemStatus.Completed, cancellationToken);

        return new TaskSummaryDto
        {
            Total = total,
            Pending = pending,
            InProgress = inProgress,
            Completed = completed
        };
    }
}
