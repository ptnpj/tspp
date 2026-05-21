using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // факторі
        Console.WriteLine("--- 1. Патерн Factory Method ---");

        ReportFactory factory = new PdfFactory();
        Report myReport = factory.CreateReport();
        myReport.Generate();

        factory = new HtmlFactory();
        myReport = factory.CreateReport();
        myReport.Generate();

        // композіт
        Console.WriteLine("\n--- 2. Патерн Composite ---");

        var mainMenu = new MenuCategory("Головне меню");
        var fileMenu = new MenuCategory("Файл");

        fileMenu.Add(new MenuItem("Відкрити"));
        fileMenu.Add(new MenuItem("Зберегти"));

        mainMenu.Add(fileMenu);
        mainMenu.Add(new MenuItem("Про програму"));

        mainMenu.Display(1);

        // стратеджі
        Console.WriteLine("\n--- 3. Патерн Strategy ---");

        var cart = new ShoppingCart();
        double initialPrice = 1000.0;
        Console.WriteLine($"Початкова ціна товару: {initialPrice} грн.");

        cart.SetStrategy(new LoyaltyDiscount());
        cart.CalculatePrice(initialPrice);

        cart.SetStrategy(new SeasonalDiscount());
        cart.CalculatePrice(initialPrice);

        Console.ReadLine(); 
    }
}

// код для факторі
public abstract class Report
{
    public abstract void Generate();
}

public class PdfReport : Report
{
    public override void Generate() => Console.WriteLine("[PDF] Генеруємо та форматуємо звіт у PDF...");
}

public class HtmlReport : Report
{
    public override void Generate() => Console.WriteLine("[HTML] Генеруємо веб-сторінку звіту у HTML...");
}

public class CsvReport : Report
{
    public override void Generate() => Console.WriteLine("[CSV] Експортуємо дані звіту у CSV таблицю...");
}

public abstract class ReportFactory
{
    public abstract Report CreateReport();
}

public class PdfFactory : ReportFactory { public override Report CreateReport() => new PdfReport(); }
public class HtmlFactory : ReportFactory { public override Report CreateReport() => new HtmlReport(); }
public class CsvFactory : ReportFactory { public override Report CreateReport() => new CsvReport(); }


// код для композіт
public interface IMenuComponent
{
    void Display(int depth);
}

public class MenuItem : IMenuComponent
{
    private string _name;
    public MenuItem(string name) => _name = name;
    public void Display(int depth) => Console.WriteLine(new string('-', depth) + " " + _name);
}

public class MenuCategory : IMenuComponent
{
    private string _name;
    private List<IMenuComponent> _components = new List<IMenuComponent>();

    public MenuCategory(string name) => _name = name;
    public void Add(IMenuComponent component) => _components.Add(component);

    public void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " [" + _name + "]");
        foreach (var component in _components)
        {
            component.Display(depth + 2);
        }
    }
}


// код для стратеджі
public interface IDiscountStrategy
{
    double ApplyDiscount(double price);
}

public class SeasonalDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double price) => price * 0.9; // знижка 10
}

public class LoyaltyDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double price) => price * 0.8; // знижка 20
}

public class PromotionalDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double price) => price * 0.7; // знижка 30
}

public class ShoppingCart
{
    private IDiscountStrategy _strategy;
    public void SetStrategy(IDiscountStrategy strategy) => _strategy = strategy;

    public void CalculatePrice(double price)
    {
        double finalPrice = _strategy.ApplyDiscount(price);
        Console.WriteLine($"Тип знижки: {_strategy.GetType().Name} -> Фінальна ціна: {finalPrice} грн.");
    }
}