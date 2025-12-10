using System;

// 1. ИНТЕРФЕЙСЫ
public interface IPrintable
{
    void Print();
}

public interface IValidatable
{
    bool Validate();
}

public interface IStorable
{
    void SaveToDatabase();
}

// 2. АБСТРАКТНЫЙ БАЗОВЫЙ КЛАСС
public abstract class Document : IPrintable, IValidatable, IStorable
{
    protected string number;
    protected string date;

    public Document()
    {
        number = "неизвестно";
        date = "неизвестно";
    }

    public Document(string num, string dt)
    {
        number = num;
        date = dt;
    }

    public abstract void Display();

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Документ {number} от {date}");
    }

    // Реализация интерфейсов
    public virtual void Print()
    {
        Console.WriteLine($"Печать документа: {number}");
    }

    public virtual bool Validate()
    {
        return !string.IsNullOrEmpty(number) && !string.IsNullOrEmpty(date);
    }

    public virtual void SaveToDatabase()
    {
        Console.WriteLine($"Сохранение документа {number} в базу данных");
    }

    public string Number
    {
        get { return number; }
        set { number = value; }
    }

    public string Date
    {
        get { return date; }
        set { date = value; }
    }
}

// 3. ПРОИЗВОДНЫЕ КЛАССЫ

public class Receipt : Document
{
    private decimal sum;

    public Receipt() : base()
    {
        sum = 0;
    }

    public Receipt(string num, string dt, decimal s) : base(num, dt)
    {
        sum = s;
    }

    public override void Display()
    {
        Console.WriteLine($"КВИТАНЦИЯ: {number} от {date}");
        Console.WriteLine($"Сумма: {sum} рублей");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Квитанция {number} от {date} на сумму {sum} руб.");
    }

    public override void Print()
    {
        Console.WriteLine($"Печать квитанции: {number} на сумму {sum} руб.");
    }

    public override bool Validate()
    {
        return base.Validate() && sum > 0;
    }

    public decimal Sum
    {
        get { return sum; }
        set { sum = value; }
    }
}

// Накладная
public class Invoice : Document
{
    private string product;
    private int quantity;

    public Invoice() : base()
    {
        product = "неизвестно";
        quantity = 0;
    }

    public Invoice(string num, string dt, string prod, int qty = 1) : base(num, dt)
    {
        product = prod;
        quantity = qty;
    }

 
    public override void Display()
    {
        Console.WriteLine($"НАКЛАДНАЯ: {number} от {date}");
        Console.WriteLine($"Товар: {product}, Количество: {quantity}");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Накладная {number} от {date} - {product} (кол-во: {quantity})");
    }

    public override void Print()
    {
        Console.WriteLine($"Печать накладной: {number} - {product}");
    }

    public override bool Validate()
    {
        return base.Validate() && !string.IsNullOrEmpty(product) && quantity > 0;
    }

    public string Product
    {
        get { return product; }
        set { product = value; }
    }

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }
}

// Счет
public class Bill : Document
{
    private decimal total;
    private string recipient;

    public Bill() : base()
    {
        total = 0;
        recipient = "неизвестно";
    }

    public Bill(string num, string dt, decimal tot, string recip = "неизвестно") : base(num, dt)
    {
        total = tot;
        recipient = recip;
    }

    public override void Display()
    {
        Console.WriteLine($"СЧЕТ: {number} от {date}");
        Console.WriteLine($"Получатель: {recipient}");
        Console.WriteLine($"Итого к оплате: {total} рублей");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Счет {number} от {date} для {recipient} на сумму {total} руб.");
    }

    public override void Print()
    {
        Console.WriteLine($"Печать счета: {number} для {recipient}");
    }

    public override bool Validate()
    {
        return base.Validate() && total > 0 && !string.IsNullOrEmpty(recipient);
    }

    public override void SaveToDatabase()
    {
        Console.WriteLine($"Сохранение счета {number} для {recipient} в финансовую систему");
    }

    public decimal Total
    {
        get { return total; }
        set { total = value; }
    }

    public string Recipient
    {
        get { return recipient; }
        set { recipient = value; }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Лабораторная работа 2 - ПОЛИМОРФИЗМ");
        Console.WriteLine("=====================================\n");

        Document[] documents = new Document[]
        {
            new Receipt("КВ-001", "23.09.2025", 1500.00m),
            new Invoice("НКЛ-001", "24.09.2025", "Ноутбук", 2),
            new Bill("СЧТ-001", "25.09.2025", 50000.00m, "ООО 'Ромашка'"),
            new Receipt("КВ-002", "26.09.2025", 2000.00m),
            new Invoice("НКЛ-002", "27.09.2025", "Монитор")
        };

        // 1. Демонстрация полиморфизма через абстрактный метод Display()
        Console.WriteLine("1. ДЕМОНСТРАЦИЯ ПОЛИМОРФИЗМА - метод Display():");
        Console.WriteLine("------------------------------------------------");
        foreach (Document doc in documents)
        {
            doc.Display(); 
            Console.WriteLine();
        }

        // 2. Демонстрация полиморфизма через виртуальный метод ShowInfo()
        Console.WriteLine("2. ДЕМОНСТРАЦИЯ ПОЛИМОРФИЗМА - метод ShowInfo():");
        Console.WriteLine("------------------------------------------------");
        foreach (Document doc in documents)
        {
            doc.ShowInfo(); 
        }
        Console.WriteLine();

        // 3. Демонстрация работы интерфейсов
        Console.WriteLine("3. ДЕМОНСТРАЦИЯ РАБОТЫ ИНТЕРФЕЙСОВ:");
        Console.WriteLine("-----------------------------------");

        Console.WriteLine("Интерфейс IPrintable:");
        foreach (IPrintable printable in documents)
        {
            printable.Print();
        }
        Console.WriteLine();
       
        Console.WriteLine("Интерфейс IValidatable:");
        foreach (IValidatable validatable in documents)
        {
            bool isValid = validatable.Validate();
            Console.WriteLine($"Документ валиден: {isValid}");
        }
        Console.WriteLine();

        Console.WriteLine("Интерфейс IStorable:");
        foreach (IStorable storable in documents)
        {
            storable.SaveToDatabase();
        }
        Console.WriteLine();

        // 4. Демонстрация приведения типов
        Console.WriteLine("4. ДЕМОНСТРАЦИЯ ПРИВЕДЕНИЯ ТИПОВ:");
        Console.WriteLine("--------------------------------");
        foreach (Document doc in documents)
        {
            if (doc is Receipt receipt)
            {
                Console.WriteLine($"Это квитанция на сумму: {receipt.Sum} руб.");
            }
            else if (doc is Invoice invoice)
            {
                Console.WriteLine($"Это накладная на товар: {invoice.Product}");
            }
            else if (doc is Bill bill)
            {
                Console.WriteLine($"Это счет для: {bill.Recipient}");
            }
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}