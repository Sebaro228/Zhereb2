using Microsoft.Extensions.Logging;

namespace BLL.Observers
{
    public class AuditLogObserver(ILogger<AuditLogObserver> logger) : IEntryObserver
    {
        public async Task OnEntryChangedAsync(EntryEvent entryEvent)
        {
            logger.LogInformation(
                "MedicalCardEntry {EntryId} event {EventType}: Status={Status}, PetId={PetId}, VetId={VeterinarianId}, TotalPrice={TotalPrice}",
                entryEvent.Entry.Id,
                entryEvent.EventType,
                entryEvent.Entry.Status,
                entryEvent.Entry.PetId,
                entryEvent.Entry.VeterinarianId,
                entryEvent.Entry.TotalPrice);
        }
    }
}
