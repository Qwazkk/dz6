public class Sentence
{
    private string[] _words;

    public Sentence(string sentence)
    {
        _words = sentence.Split(' ');
    }

    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= _words.Length)
                throw new IndexOutOfRangeException();
            return _words[index];
        }
        set
        {
            if (index < 0 || index >= _words.Length)
                throw new IndexOutOfRangeException();
            _words[index] = value;
        }
    }
    public string[] GetWords() => _words;
}
