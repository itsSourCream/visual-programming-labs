using System.Collections.ObjectModel;
using System.Collections.Specialized;
namespace StockInventory;
public interface IDirectoryService
{
    event NotifyCollectionChangedEventHandler? Changed;
    StockItem[] Snapshot();
    void Save(StockItem contact);
    void Delete(int id);
}
public sealed class DirectoryService : IDirectoryService
{
    private readonly ObservableCollection<StockItem> contacts = new();
    private readonly object gate = new();
    private int nextId;
    public event NotifyCollectionChangedEventHandler? Changed;
    public DirectoryService() => contacts.CollectionChanged += (sender, args) => Changed?.Invoke(sender, args);
    public StockItem[] Snapshot()
    {
        lock (gate) return contacts.Select(contact => contact with { }).ToArray();
    }
    public void Save(StockItem contact)
    {
        lock (gate)
        {
            if (contact.Id == 0) contacts.Add(contact with { Id = ++nextId });
            else
            {
                var old = contacts.FirstOrDefault(item => item.Id == contact.Id);
                if (old is not null) contacts[contacts.IndexOf(old)] = contact with { };
            }
        }
    }
    public void Delete(int id)
    {
        lock (gate)
        {
            var old = contacts.FirstOrDefault(item => item.Id == id);
            if (old is not null) contacts.Remove(old);
        }
    }
}
