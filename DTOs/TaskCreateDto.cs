namespace TaskApi.DTOs;

public class TaskCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskStatusDto Status { get; set; } = TaskStatusDto.Pending;
    public string? Remarks { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
