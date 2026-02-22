using TaskApi.Common;
using TaskApi.DTOs;
using TaskApi.Entities;
using TaskApi.Repositories;

namespace TaskApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        return entity?.ToResponseDto();
    }

    public async Task<PagedResultDto<TaskResponseDto>> GetPagedAsync(TaskQueryDto query, CancellationToken cancellationToken = default)
    {
        var paged = await _repository.GetPagedAsync(query, cancellationToken);
        return new PagedResultDto<TaskResponseDto>
        {
            Items = paged.Items.Select(e => e.ToResponseDto()).ToList(),
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize,
            TotalRecords = paged.TotalRecords
        };
    }

    public async Task<TaskResponseDto> CreateAsync(TaskCreateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = dto.ToEntity();
        var created = await _repository.AddAsync(entity, cancellationToken);
        return created.ToResponseDto();
    }

    public async Task<TaskResponseDto?> UpdateAsync(int id, TaskUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdForUpdateAsync(id, cancellationToken);
        if (entity == null)
            return null;

        entity.ApplyUpdate(dto);
        _repository.Update(entity);
        await _repository.SaveChangesAsync(cancellationToken);

        return entity.ToResponseDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdForUpdateAsync(id, cancellationToken);
        if (entity == null)
            return false;

        _repository.Delete(entity);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<TaskSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetSummaryAsync(cancellationToken);
    }
}
