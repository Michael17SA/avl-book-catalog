namespace AvlBookCatalog;

internal sealed class Book
{
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
}

internal sealed class AvlNode
{
    public AvlNode(Book book)
    {
        Book = book;
        Height = 1;
    }

    public Book Book { get; }
    public AvlNode? Left { get; set; }
    public AvlNode? Right { get; set; }
    public int Height { get; set; }
}

internal sealed class AvlTree
{
    public AvlNode? Root { get; private set; }

    public void Insert(Book book)
    {
        Root = InsertNode(Root, book);
    }

    public void PrintInOrder()
    {
        PrintInOrder(Root);
    }

    private static AvlNode InsertNode(AvlNode? node, Book book)
    {
        if (node is null)
        {
            return new AvlNode(book);
        }

        if (book.Year < node.Book.Year)
        {
            node.Left = InsertNode(node.Left, book);
        }
        else if (book.Year > node.Book.Year)
        {
            node.Right = InsertNode(node.Right, book);
        }
        else
        {
            return node;
        }

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        int balance = GetBalance(node);

        if (balance > 1 && book.Year < node.Left!.Book.Year)
        {
            return RotateRight(node);
        }

        if (balance < -1 && book.Year > node.Right!.Book.Year)
        {
            return RotateLeft(node);
        }

        if (balance > 1 && book.Year > node.Left!.Book.Year)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        if (balance < -1 && book.Year < node.Right!.Book.Year)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    private static int GetHeight(AvlNode? node)
    {
        return node?.Height ?? 0;
    }

    private static int GetBalance(AvlNode? node)
    {
        return node is null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
    }

    private static AvlNode RotateRight(AvlNode node)
    {
        AvlNode newRoot = node.Left!;
        AvlNode? transferNode = newRoot.Right;

        newRoot.Right = node;
        node.Left = transferNode;

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        newRoot.Height = 1 + Math.Max(GetHeight(newRoot.Left), GetHeight(newRoot.Right));

        return newRoot;
    }

    private static AvlNode RotateLeft(AvlNode node)
    {
        AvlNode newRoot = node.Right!;
        AvlNode? transferNode = newRoot.Left;

        newRoot.Left = node;
        node.Right = transferNode;

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        newRoot.Height = 1 + Math.Max(GetHeight(newRoot.Left), GetHeight(newRoot.Right));

        return newRoot;
    }

    private static void PrintInOrder(AvlNode? node)
    {
        if (node is null)
        {
            return;
        }

        PrintInOrder(node.Left);
        Console.WriteLine($"{node.Book.Title} - {node.Book.Author} ({node.Book.Year})");
        PrintInOrder(node.Right);
    }
}

internal static class Program
{
    private static void Main()
    {
        AvlTree tree = new();

        List<Book> books =
        [
            new("The Silent Patient", "Alex Michaelides", 2019),
            new("The Great Gatsby", "F. Scott Fitzgerald", 1925),
            new("To Kill a Mockingbird", "Harper Lee", 1960),
            new("Things Fall Apart", "Chinua Achebe", 1958)
        ];

        foreach (Book book in books)
        {
            tree.Insert(book);
        }

        Console.WriteLine("Books sorted by publication year:");
        tree.PrintInOrder();
    }
}
