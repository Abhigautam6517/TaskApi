using TaskApi.DTOs;
using TaskApi.Entities;

namespace TaskApi.Common;

public static class TaskMapping
{
    public static TaskResponseDto ToResponseDto(this TaskItem entity)
    {
        return new TaskResponseDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate,
            Status = (TaskStatusDto)entity.Status,
            Remarks = entity.Remarks,
            CreatedOn = entity.CreatedOn,
            LastUpdatedOn = entity.LastUpdatedOn,
            CreatedBy = entity.CreatedBy,
            LastUpdatedBy = entity.LastUpdatedBy
        };
    }

    public static TaskItem ToEntity(this TaskCreateDto dto)
    {
        return new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Status = (TaskItemStatus)dto.Status,
            Remarks = dto.Remarks,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };
    }

    public static void ApplyUpdate(this TaskItem entity, TaskUpdateDto dto)
    {
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.DueDate = dto.DueDate;
        entity.Status = (TaskItemStatus)dto.Status;
        entity.Remarks = dto.Remarks;
        entity.LastUpdatedOn = DateTime.UtcNow;
        entity.LastUpdatedBy = dto.LastUpdatedBy;
    }
}
