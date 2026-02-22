using TaskApi.DTOs;
using TaskApi.Entities;

namespace TaskApi.Repositories;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<TaskItem>> GetPagedAsync(TaskQueryDto query, CancellationToken cancellationToken = default);
    Task<TaskItem> AddAsync(TaskItem entity, CancellationToken cancellationToken = default);
    void Update(TaskItem entity);
    void Delete(TaskItem entity);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<TaskSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
