abstract class Book
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string Genre { get; private set; }
    public double Price { get; private set; }
    public int SoldCount { get; private set; }

    public Book(string title, string author, string genre, double price)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Price = price;
        SoldCount = 0;
    }

    public abstract string GetBookType();

    public void ChangeSoldCount(int amount)
    {
        SoldCount += amount;
    }

    public void Display()
    {
        Console.WriteLine(Title + " | " + Author + " | " + Genre +
            " | " + GetBookType() + " | Price: " + Price +
            " | Sold: " + SoldCount);
    }
}

class PhysicalBook : Book
{
    public PhysicalBook(string title, string author, string genre, double price)
        : base(title, author, genre, price) { }

    public override string GetBookType()
    {
        return "Physical Book";
    }
}

class EBook : Book
{
    public EBook(string title, string author, string genre, double price)
        : base(title, author, genre, price) { }

    public override string GetBookType()
    {
        return "EBook";
    }
}

class Customer
{
    public string Name { get; private set; }
    public double DiscountRate { get; private set; }

    public Customer(string name, double discountRate)
    {
        Name = name;
        DiscountRate = discountRate;
    }
}

class Order
{
    public int Id { get; private set; }
    public Customer Customer { get; private set; }
    public bool IsCancelled { get; private set; }

    private Book[] books = new Book[20];
    private int[] quantities = new int[20];
    private int itemCount;

    public Order(int id, Customer customer)
    {
        Id = id;
        Customer = customer;
        IsCancelled = false;
        itemCount = 0;
    }

    public void AddBook(Book book, int quantity)
    {
        if (itemCount < books.Length && quantity > 0 && !IsCancelled)
        {
            books[itemCount] = book;
            quantities[itemCount] = quantity;
            itemCount++;
            book.ChangeSoldCount(quantity);
        }
    }

    public double CalculateTotal()
    {
        double total = 0;

        if (!IsCancelled)
        {
            for (int i = 0; i < itemCount; i++)
                total += books[i].Price * quantities[i];
        }

        return total - total * Customer.DiscountRate;
    }

    public void Cancel()
    {
        if (IsCancelled) return;

        for (int i = 0; i < itemCount; i++)
            books[i].ChangeSoldCount(-quantities[i]);

        IsCancelled = true;
    }

    public void Display()
    {
        if (IsCancelled)
        {
            Console.WriteLine("This order is cancelled.");
            return;
        }

        Console.WriteLine("Order ID: " + Id);
        Console.WriteLine("Customer: " + Customer.Name);

        for (int i = 0; i < itemCount; i++)
            Console.WriteLine(books[i].Title + " x " + quantities[i]);

        Console.WriteLine("Total after discount: " + CalculateTotal());
    }
}

class Program
{
    static Book[] catalog = new Book[100];
    static int bookCount = 0;
    static Order[] orders = new Order[100];
    static int orderCount = 0;

    static void AddBook()
    {
        if (bookCount == catalog.Length)
        {
            Console.WriteLine("Catalog is full.");
            return;
        }

        Console.Write("Title: ");
        string title = Console.ReadLine();
        Console.Write("Author: ");
        string author = Console.ReadLine();
        Console.Write("Genre: ");
        string genre = Console.ReadLine();
        Console.Write("Price: ");
        double price = Convert.ToDouble(Console.ReadLine());
        Console.Write("Type (1 = Physical, 2 = EBook): ");
        string type = Console.ReadLine();

        if (type == "1")
            catalog[bookCount] = new PhysicalBook(title, author, genre, price);
        else if (type == "2")
            catalog[bookCount] = new EBook(title, author, genre, price);
        else
        {
            Console.WriteLine("Invalid book type.");
            return;
        }

        bookCount++;
        Console.WriteLine("Book added.");
    }

    static void RemoveBook()
    {
        Console.Write("Title to remove: ");
        string title = Console.ReadLine();

        for (int i = 0; i < bookCount; i++)
        {
            if (catalog[i].Title.ToLower() == title.ToLower())
            {
                for (int j = i; j < bookCount - 1; j++)
                    catalog[j] = catalog[j + 1];

                bookCount--;
                Console.WriteLine("Book removed.");
                return;
            }
        }

        Console.WriteLine("Book not found.");
    }

    static void SearchBooks()
    {
        Console.Write("Search by title, author, or genre: ");
        string word = Console.ReadLine().ToLower();
        bool found = false;

        for (int i = 0; i < bookCount; i++)
        {
            Book book = catalog[i];

            if (book.Title.ToLower().Contains(word) ||
                book.Author.ToLower().Contains(word) ||
                book.Genre.ToLower().Contains(word))
            {
                book.Display();
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("No books found.");
    }

    static int FindBook(string title)
    {
        for (int i = 0; i < bookCount; i++)
            if (catalog[i].Title.ToLower() == title.ToLower())
                return i;

        return -1;
    }

    static void PlaceOrder()
    {
        if (orderCount == orders.Length)
        {
            Console.WriteLine("Cannot add more orders.");
            return;
        }

        Console.Write("Customer name: ");
        string name = Console.ReadLine();
        Console.Write("Discount percent (example 10): ");
        double discount = Convert.ToDouble(Console.ReadLine()) / 100;

        Customer customer = new Customer(name, discount);
        Order order = new Order(orderCount + 1, customer);

        while (true)
        {
            Console.Write("Book title (or done): ");
            string title = Console.ReadLine();
            if (title.ToLower() == "done") break;

            int index = FindBook(title);

            if (index == -1)
                Console.WriteLine("Book not found.");
            else
            {
                Console.Write("Quantity: ");
                int quantity = Convert.ToInt32(Console.ReadLine());
                order.AddBook(catalog[index], quantity);
            }
        }

        orders[orderCount] = order;
        orderCount++;
        order.Display();
    }

    static void CancelOrder()
    {
        Console.Write("Order ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < orderCount; i++)
        {
            if (orders[i].Id == id)
            {
                if (orders[i].IsCancelled)
                    Console.WriteLine("Order already cancelled.");
                else
                {
                    orders[i].Cancel();
                    Console.WriteLine("Order cancelled.");
                }
                return;
            }
        }

        Console.WriteLine("Order not found.");
    }

    static void ShowBestsellers()
    {
        for (int i = 0; i < bookCount - 1; i++)
        {
            for (int j = 0; j < bookCount - 1 - i; j++)
            {
                if (catalog[j].SoldCount < catalog[j + 1].SoldCount)
                {
                    Book temp = catalog[j];
                    catalog[j] = catalog[j + 1];
                    catalog[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("Bestselling books:");
        for (int i = 0; i < bookCount; i++)
            catalog[i].Display();
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== Book Store =====");
            Console.WriteLine("1. Add book");
            Console.WriteLine("2. Remove book");
            Console.WriteLine("3. Search books");
            Console.WriteLine("4. Place order");
            Console.WriteLine("5. Cancel order");
            Console.WriteLine("6. Show bestselling books");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            if (choice == "1") AddBook();
            else if (choice == "2") RemoveBook();
            else if (choice == "3") SearchBooks();
            else if (choice == "4") PlaceOrder();
            else if (choice == "5") CancelOrder();
            else if (choice == "6") ShowBestsellers();
            else if (choice == "0") break;
            else Console.WriteLine("Invalid choice.");
        }
    }
}