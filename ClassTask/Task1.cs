using System;

namespace ClassTask;

public class Task1
{
    private double Firstname { get; set; }
    private double Secondname { get; set; }


    public Task1(double firstname, double secondname)
    {
        Firstname = firstname;
        Secondname = secondname;
    }


    public double Sum()
    {
        return Firstname + Secondname;
    }


    public double Subcract()
    {
        return Firstname - Secondname;
    }


    public double Multiplication()
    {
        return Firstname * Secondname;
    }


    public double Division()
    {
        return Firstname / Secondname;
    }

}
