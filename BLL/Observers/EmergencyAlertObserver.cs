using Microsoft.Extensions.Logging;

namespace BLL.Observers
{
    public class EmergencyAlertObserver(ILogger<EmergencyAlertObserver> logger) : IEntryObserver
    {
        public async Task OnEntryChangedAsync(EntryEvent entryEvent)
        {
            if (entryEvent.EventType == EntryEventType.EmergencyCreated)
            {
                logger.LogWarning(
                    "EMERGENCY appointment {EntryId} created for Pet {PetId} with Veterinarian {VeterinarianId} at {AppointmentTime}",
                    entryEvent.Entry.Id,
                    entryEvent.Entry.PetId,
                    entryEvent.Entry.VeterinarianId,
                    entryEvent.Entry.AppointmentTime);
            }
        }
    }
}
