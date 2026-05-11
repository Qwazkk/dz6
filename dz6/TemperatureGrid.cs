public class TemperatureGrid
{
    private double[,] _grid = new double[5, 5];

    public double this[int row, int col]
    {
        get
        {
            if (row < 0 || row >= _grid.GetLength(0) || col < 0 || col >= _grid.GetLength(1))
                throw new IndexOutOfRangeException();
            return _grid[row, col];
        }
        set
        {
            if (row < 0 || row >= _grid.GetLength(0) || col < 0 || col >= _grid.GetLength(1))
                throw new IndexOutOfRangeException();
            _grid[row, col] = value;
        }
    }
}
