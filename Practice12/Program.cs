using System;

//1
public static class Calculator
{
    public static double Plus(double a, double b) => a + b;
    public static double Minus(double a, double b) => a - b;
    public static double Umnoj(double a, double b) => a * b;
    public static double Del(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Делить на ноль нельзя");
            return double.NaN;
        }
        return a / b;
    }
}

//2
public static class ProgramConfig
{
    public const string Version = "1";
    public const string Name = "Павел";

    public static void Conf()
    {
        Console.WriteLine("Версия программы: "+Version);
        Console.WriteLine("Разработчик: "+Name);
    }
}

//3
public class ObjectCounter
{
    private static int count = 0;

    public ObjectCounter()
    {
        count++;
    }

    public static int GetCount() => count;

    public static void ShowCount()
    {
        Console.WriteLine("Создано объектов: "+count);
    }
}

//4
public class Book
{
    private readonly string ISBN;
    public string Title { get; set; }
    public string Author { get; set; }

    public Book(string isbn, string title, string author)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"ISBN: {ISBN}, Название: {Title}, Автор: {Author}");
    }
}

//5
public static class Settings
{
    private static readonly string path;


    static Settings()
    {
        path = "C://path";
    }

    public static void ShowPAth()
    {
        Console.WriteLine("Путь к конфигурационному файлу:" +path);
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("ex1");
        Console.WriteLine($"5 + 2 = {Calculator.Plus(5, 2)}");
        Console.WriteLine($"9 - 2 = {Calculator.Minus(9, 2)}");
        Console.WriteLine($"6 * 7 = {Calculator.Umnoj(6, 7)}");
        Console.WriteLine($"8 / 3 = {Calculator.Del(8, 2)}");
        Console.WriteLine($"5 / 0 = {Calculator.Del(5, 0)}");

        Console.WriteLine("ex2");
        ProgramConfig.Conf();

        Console.WriteLine("ex3");
        var obj1 = new ObjectCounter();
        var obj2 = new ObjectCounter();
        var obj3 = new ObjectCounter();
        var obj4 = new ObjectCounter();
        ObjectCounter.ShowCount();

        Console.WriteLine("ex4");
        var book = new Book("978-5-00244-877-7", "Книга цитат папича", "Каширский М.; Садыков Х.");
        book.ShowInfo();


        Console.WriteLine("ex5");
        Settings.ShowPAth();
    }
}