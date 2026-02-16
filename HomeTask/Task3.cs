using System;

namespace HomeTask;

public class Task3
{
    private int day;
    
    private int month;
    private int year;

    public Task3(int day, int month, int year)
    {
        this.day = day;
        this.month = month;
        this.year = year;
    }
    public void SetDate(int d, int m, int y)
    {
        day = d;     
        month = m;     
        year = y;     
    }
    public int GetDay()
    {
        return day;
    }

    public int GetMonth()
    {
        return month;
    }
    public int GetYear()
    {
        return year;
    }
    public string Tostring()
    {
        
        return day.ToString("00") + "/" + 
               month.ToString("00") + "/" +
               year;
    }
}
