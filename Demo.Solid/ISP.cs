using System;

namespace Demo.Solid;

public interface IMath
{
    double Sum(double x, double y);
    double Multiply(double x, double y);
    double Divide(double x, double y);


}

public interface IAdvMath
{
    double Pow(double x, double y);
    double Cos(double x);
}

public class SimpleMath : IMath
{

    public double Divide(double x, double y)
    {
        throw new NotImplementedException();
    }

    public double Multiply(double x, double y)
    {
        return x * y;
    }


    public double Sum(double x, double y)
    {
        return x + y;
    }
}


public class ComplexMath : IMath, IAdvMath
{
    public double Cos(double x)
    {
        throw new NotImplementedException();
    }

    public double Divide(double x, double y)
    {
        throw new NotImplementedException();
    }

    public double Multiply(double x, double y)
    {
        throw new NotImplementedException();
    }

    public double Pow(double x, double y)
    {
        throw new NotImplementedException();
    }

    public double Sum(double x, double y)
    {
        throw new NotImplementedException();
    }
}