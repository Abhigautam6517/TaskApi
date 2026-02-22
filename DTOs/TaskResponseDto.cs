namespace TaskApi.DTOs;

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskStatusDto Status { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? LastUpdatedOn { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? LastUpdatedBy { get; set; }
}
