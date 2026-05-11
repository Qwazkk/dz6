public class PhoneBook
{
    private List<Contact> _contacts = new List<Contact>();

    public void AddContact(string name, string phone)
    {
        _contacts.Add(new Contact(name, phone));
    }

    public string this[string name]
    {
        get
        {
            foreach (var contact in _contacts)
            {
                if (contact.Name == name)
                    return contact.Phone;
            }
            return "Контакт не найден";
        }
    }
}
