using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Globalization;
interface IDataPersistence<T>
{
    void Save(string filePath, T data);
    T Load(string filePath);
}

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }

    public Book() { }
    public Book(string title, string author, decimal price)
    {
        Title = title;
        Author = author;
        Price = price;
    }

    public override string ToString() =>
        $"{Title} автор: {Author}, Ціна: {Price.ToString("C", new CultureInfo("uk-UA"))}";
}

class Customer
{
    public string LastName { get; set; }
    public List<Book> PurchasedBooks { get; set; } = new List<Book>();

    public Customer() { }
    public Customer(string lastName) => LastName = lastName;

    public decimal TotalSpent() => PurchasedBooks.Sum(b => b.Price);
}

class BookStore : IDataPersistence<BookStore>
{
    public List<Book> Catalog { get; set; } = new List<Book>();
    public List<Customer> Customers { get; set; } = new List<Customer>();

    public void AddBook(Book book) => Catalog.Add(book);

    public void AddCustomerPurchase(string lastName, Book book)
    {
        var customer = Customers.Find(c => c.LastName == lastName);
        if (customer == null)
        {
            customer = new Customer(lastName);
            Customers.Add(customer);
        }
        customer.PurchasedBooks.Add(book);
    }

    public decimal GetCustomerTotal(string lastName)
    {
        var customer = Customers.Find(c => c.LastName == lastName);
        return customer?.TotalSpent() ?? 0;
    }

    public List<Book> GetCustomerPurchases(string lastName)
    {
        var customer = Customers.Find(c => c.LastName == lastName);
        return customer?.PurchasedBooks ?? new List<Book>();
    }

    public decimal GetTotalProfit() => Customers.Sum(c => c.TotalSpent());

    public void Save(string filePath, BookStore data)
    {
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    public BookStore Load(string filePath)
    {
        if (!File.Exists(filePath)) return new BookStore();
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<BookStore>(json);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        string filePath = "bookstore.json";
        BookStore store = new BookStore().Load(filePath);

        while (true)
        {
            Console.WriteLine("\n=== Меню Книжкового магазину ===");
            Console.WriteLine("1. Додати книгу до каталогу");
            Console.WriteLine("2. Зареєструвати покупку клієнта");
            Console.WriteLine("3. Показати суму покупок клієнта");
            Console.WriteLine("4. Показати загальний прибуток магазину");
            Console.WriteLine("5. Показати каталог книжок");
            Console.WriteLine("6. Вийти");
            Console.Write("Виберіть опцію: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Назва книги: ");
                    string title = Console.ReadLine();
                    Console.Write("Автор: ");
                    string author = Console.ReadLine();
                    Console.Write("Ціна: ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                    {
                        Console.WriteLine("Некоректна ціна!");
                        break;
                    }
                    store.AddBook(new Book(title, author, price));
                    store.Save(filePath, store);
                    Console.WriteLine("Книга додана до каталогу.");
                    break;

                case "2":
                    Console.Write("Прізвище клієнта: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Назва книги для покупки: ");
                    string bookTitle = Console.ReadLine();
                    var bookToBuy = store.Catalog.Find(b => b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));
                    if (bookToBuy != null)
                    {
                        store.AddCustomerPurchase(lastName, bookToBuy);
                        store.Save(filePath, store);
                        Console.WriteLine("Покупка зареєстрована.");
                    }
                    else
                    {
                        Console.WriteLine("Книга не знайдена у каталозі.");
                    }
                    break;

                case "3":
                    Console.Write("Прізвище клієнта: ");
                    string ln = Console.ReadLine();
                    decimal total = store.GetCustomerTotal(ln);
                    Console.WriteLine($"Сума покупок {ln}: {total.ToString("C", new CultureInfo("uk-UA"))}");
                    var purchases = store.GetCustomerPurchases(ln);
                    if (purchases.Count > 0)
                    {
                        Console.WriteLine("Куплені книги:");
                        foreach (var b in purchases)
                            Console.WriteLine($"- {b}");
                    }
                    else
                    {
                        Console.WriteLine("Цей клієнт ще нічого не купував.");
                    }
                    break;

                case "4":
                    Console.WriteLine($"Загальний прибуток магазину: {store.GetTotalProfit().ToString("C", new CultureInfo("uk-UA"))}");
                    break;

                case "5":
                    Console.WriteLine("Каталог книжок:");
                    if (store.Catalog.Count == 0)
                        Console.WriteLine("Каталог порожній.");
                    else
                        foreach (var b in store.Catalog)
                            Console.WriteLine($"- {b}");
                    break;

                case "6":
                    Console.WriteLine("Вихід...");
                    return;

                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    break;
            }
        }
    }
}
