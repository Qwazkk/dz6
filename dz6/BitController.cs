public class BitController
{
    private byte _data = 0;

    public int this[int bitIndex]
    {
        get
        {
            if (bitIndex < 0 || bitIndex > 7)
                throw new IndexOutOfRangeException();
            return (_data & (1 << bitIndex)) != 0 ? 1 : 0;
        }
        set
        {
            if (bitIndex < 0 || bitIndex > 7)
                throw new IndexOutOfRangeException();
            if (value == 0)
                _data &= (byte)~(1 << bitIndex);
            else
                _data |= (byte)(1 << bitIndex);
        }
    }
}
