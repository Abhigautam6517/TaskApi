using TaskApi.DTOs;

namespace TaskApi.Services;

public interface ITaskService
{
    Task<TaskResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<TaskResponseDto>> GetPagedAsync(TaskQueryDto query, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> CreateAsync(TaskCreateDto dto, CancellationToken cancellationToken = default);
    Task<TaskResponseDto?> UpdateAsync(int id, TaskUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
