using System;

namespace HomeTask;

public class Task1
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Task1(string Title, string Author, int Year)
    {
        this.Title = Title;
        this.Author = Author;
        this.Year = Year;
    }

    public string Getinfo()
    {
        return $"Title :{Title}\nMualif: {Author}\nSol: {Year}\n";
    }
    public bool IsPublishedRecently()
    {
        if(Year > 2010)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}


