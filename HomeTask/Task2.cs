using System;

namespace HomeTask;

public class Task2
{
    private double radius;
    private double PI = 3.14;

    public Task2(double radius)
    {
        this.radius = radius;
    }
    public Task2()
    {
        this.radius = 0.0;
    }
    public void SetRadius(double value)
    {
        if(value >= 0)
        {
            radius = value;
        }
    }
    public double Getradius()
    {
        return radius;
    }

    public double GetArea()
    {
        return PI * radius * radius;
    }

    public double GetDiameter()
    {
        return radius * 2;
    }


    public double GetCirc()
    {
        return 2 * PI * radius;
    }
}
