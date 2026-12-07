namespace BLL.Observers
{
    public interface IEntryObserver
    {
        Task OnEntryChangedAsync(EntryEvent entryEvent);
    }
}
