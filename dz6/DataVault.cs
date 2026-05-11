public class DataVault
{
    private string[] _items = new string[10];

    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= _items.Length)
                throw new IndexOutOfRangeException();
            return _items[index];
        }
        set
        {
            if (string.IsNullOrEmpty(value))
                return;
            if (index < 0 || index >= _items.Length)
                throw new IndexOutOfRangeException();
            _items[index] = value;
        }
    }

    public string this[string indexStr]
    {
        get
        {
            if (int.TryParse(indexStr, out int index))
            {
                return this[index];
            }
            throw new ArgumentException("Некорректный формат индекса");
        }
        set
        {
            if (int.TryParse(indexStr, out int index))
            {
                this[index] = value;
            }
        }
    }
}
