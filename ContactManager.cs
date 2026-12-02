namespace InventarioApp;

public sealed record Contact(string Name, string PhoneNumber);

public sealed class ContactManager
{
    private readonly List<Contact> _contacts = [];

    public IReadOnlyList<Contact> Contacts => _contacts;

    public Contact AddContact(string name, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        var contact = new Contact(name.Trim(), phoneNumber.Trim());
        _contacts.Add(contact);

        return contact;
    }
}
