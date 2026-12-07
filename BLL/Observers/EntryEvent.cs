using Zhereb2.Models;

namespace BLL.Observers
{
    public record EntryEvent(
        EntryEventType EventType,
        MedicalCardEntry Entry,
        Pet? Pet = null,
        Veterinarian? Veterinarian = null);
}
