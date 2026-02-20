public interface IShapeSeries
{
    int CurrentShapeArea { get; set; }
    void GetNextArea();
    void ResetSeries();
}

public class SquareSeries : IShapeSeries
{
    private int _sideLength = 1;

    public int CurrentShapeArea { get; set; }

    public void GetNextArea()
    {
        CurrentShapeArea = _sideLength * _sideLength;
        _sideLength++;
    }

    public void ResetSeries()
    {
        _sideLength = 1;
        CurrentShapeArea = 0;
    }
}

public class CircleSeries : IShapeSeries
{
    private int _radius = 1;

    public int CurrentShapeArea { get; set; }

    public void GetNextArea()
    {
        CurrentShapeArea = (int)(Math.PI * _radius * _radius);
        _radius++;
    }

    public void ResetSeries()
    {
        _radius = 1;
        CurrentShapeArea = 0;
    }
}