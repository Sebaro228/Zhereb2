using Microsoft.Extensions.Logging;

namespace BLL.Observers
{
    public class VaccinationReminderObserver(ILogger<VaccinationReminderObserver> logger) : IEntryObserver
    {
        public async Task OnEntryChangedAsync(EntryEvent entryEvent)
        {
            if (entryEvent.EventType == EntryEventType.Vaccinated &&
                entryEvent.Entry.RevaccinationDate.HasValue)
            {
                logger.LogInformation(
                    "Vaccination completed for Pet {PetId} (Entry {EntryId}). Next revaccination date: {RevaccinationDate}",
                    entryEvent.Entry.PetId,
                    entryEvent.Entry.Id,
                    entryEvent.Entry.RevaccinationDate.Value);
            }
        }
    }
}
