namespace TaskApi.DTOs;

public class TaskUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskStatusDto Status { get; set; }
    public string? Remarks { get; set; }
    public string LastUpdatedBy { get; set; } = string.Empty;
}
