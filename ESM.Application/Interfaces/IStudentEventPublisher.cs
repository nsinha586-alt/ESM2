
using ESM.Application.Events;

namespace ESM.Application.Interfaces;

public interface IStudentEventPublisher
{
    Task PublishStudentRegisteredAsync(
        StudentRegisteredEvent studentEvent);
}
