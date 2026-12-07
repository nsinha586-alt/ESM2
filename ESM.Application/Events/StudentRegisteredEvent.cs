
namespace ESM.Application.Events;

public class StudentRegisteredEvent
{
    public Guid EventId { get; set; } = Guid.NewGuid();

    public int StudentId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
