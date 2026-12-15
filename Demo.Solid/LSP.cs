using System;

namespace Demo.Solid;

public class Geometry
{
    public static IArea GetRectangle(int unit1, int? unit2=null)
    {
        if (unit2 is null)
        {
            return new Square{ EdgeLength = unit1};            
        }
        //bir biçimde....
        return new Rectangle{ Width = unit1, Height=unit2.Value};
    }
}

public interface IArea
{
    double GetArea();
}
public class Rectangle : IArea
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }

    public double GetArea() =>Width * Height;
}

public class Square : IArea // : Rectangle
{
    public int EdgeLength { get; set; }
    // public override int Width { get => base.Width; set { base.Width = value; base.Height = value; } }
    // public override int Height { get => base.Height; set { base.Width = value; base.Height = value; } }
    public double GetArea()
    {
       return Math.Pow(EdgeLength,2);
    }
}

