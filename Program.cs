// A simple library that holds up to five books, one variable per slot.
// Books can be added, removed, searched for, checked out (up to three at a time) and checked in.
string book1 = "", book2 = "", book3 = "", book4 = "", book5 = "";

// One checked-out flag per slot. A flag is only true while its slot holds a title.
bool book1CheckedOut = false, book2CheckedOut = false, book3CheckedOut = false, book4CheckedOut = false, book5CheckedOut = false;

// The most books that can be checked out at the same time.
const int MaxBorrowed = 3;

Console.WriteLine("Welcome to the Library!");
DisplayBooks();

while (true)
{
    Console.WriteLine();
    Console.Write("Enter an action (add/remove/search/checkout/checkin/exit): ");
    string? input = Console.ReadLine();

    // No more input (end of file): leave the loop
    if (input == null)
    {
        Console.WriteLine("Goodbye!");
        break;
    }

    string action = input.Trim().ToLowerInvariant();

    if (action == "exit")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else if (action == "add")
    {
        if (CountBooks() == 5)
        {
            Console.WriteLine("The library is full. No more books can be added.");
        }
        else
        {
            AddBook();
        }
        DisplayBooks();
    }
    else if (action == "remove")
    {
        if (CountBooks() == 0)
        {
            Console.WriteLine("There are no books to remove.");
        }
        else
        {
            RemoveBook();
        }
        DisplayBooks();
    }
    else if (action == "search")
    {
        SearchBook();
    }
    else if (action == "checkout")
    {
        if (CountBooks() == 0)
        {
            Console.WriteLine("There are no books to check out.");
        }
        else if (CountBorrowed() == MaxBorrowed)
        {
            Console.WriteLine($"You have already checked out {MaxBorrowed} books. Check one in before checking out another.");
        }
        else
        {
            CheckOutBook();
        }
        DisplayBooks();
    }
    else if (action == "checkin")
    {
        if (CountBorrowed() == 0)
        {
            Console.WriteLine("You have no books to check in.");
        }
        else
        {
            CheckInBook();
        }
        DisplayBooks();
    }
    else
    {
        Console.WriteLine($"Invalid action \"{input.Trim()}\". Please type add, remove, search, checkout, checkin, or exit.");
    }
}

// Counts how many slots currently hold a book.
int CountBooks()
{
    int count = 0;
    if (book1 != "") count++;
    if (book2 != "") count++;
    if (book3 != "") count++;
    if (book4 != "") count++;
    if (book5 != "") count++;
    return count;
}

// Counts how many books are currently checked out.
int CountBorrowed()
{
    int count = 0;
    if (book1CheckedOut) count++;
    if (book2CheckedOut) count++;
    if (book3CheckedOut) count++;
    if (book4CheckedOut) count++;
    if (book5CheckedOut) count++;
    return count;
}

// True if the stored title is filled in and equals the input, ignoring case.
bool Matches(string stored, string input)
{
    return !string.IsNullOrEmpty(stored) && string.Equals(stored, input, StringComparison.OrdinalIgnoreCase);
}

void AddBook()
{
    Console.Write("Enter the title of the book to add: ");
    string title = (Console.ReadLine() ?? "").Trim();

    if (title == "")
    {
        Console.WriteLine("Title cannot be empty.");
    }
    else if (Matches(book1, title) || Matches(book2, title) || Matches(book3, title)
        || Matches(book4, title) || Matches(book5, title))
    {
        Console.WriteLine($"\"{title}\" is already in the library.");
    }
    else
    {
        // Store the title in the first empty slot
        if (book1 == "") book1 = title;
        else if (book2 == "") book2 = title;
        else if (book3 == "") book3 = title;
        else if (book4 == "") book4 = title;
        else book5 = title;
        Console.WriteLine($"\"{title}\" has been added.");
    }
}

void RemoveBook()
{
    Console.Write("Enter the title of the book to remove: ");
    string title = (Console.ReadLine() ?? "").Trim();

    if (title == "")
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    // Clear the first matching slot and report the stored spelling.
    // A checked-out book is refused before its slot is cleared.
    string removed;
    if (Matches(book1, title))
    {
        if (book1CheckedOut)
        {
            Console.WriteLine($"\"{book1}\" is checked out and cannot be removed. Check it in first.");
            return;
        }
        removed = book1; book1 = "";
    }
    else if (Matches(book2, title))
    {
        if (book2CheckedOut)
        {
            Console.WriteLine($"\"{book2}\" is checked out and cannot be removed. Check it in first.");
            return;
        }
        removed = book2; book2 = "";
    }
    else if (Matches(book3, title))
    {
        if (book3CheckedOut)
        {
            Console.WriteLine($"\"{book3}\" is checked out and cannot be removed. Check it in first.");
            return;
        }
        removed = book3; book3 = "";
    }
    else if (Matches(book4, title))
    {
        if (book4CheckedOut)
        {
            Console.WriteLine($"\"{book4}\" is checked out and cannot be removed. Check it in first.");
            return;
        }
        removed = book4; book4 = "";
    }
    else if (Matches(book5, title))
    {
        if (book5CheckedOut)
        {
            Console.WriteLine($"\"{book5}\" is checked out and cannot be removed. Check it in first.");
            return;
        }
        removed = book5; book5 = "";
    }
    else
    {
        Console.WriteLine($"\"{title}\" was not found in the library.");
        return;
    }
    Console.WriteLine($"\"{removed}\" has been removed.");
}

// Reports whether a title is in the library and whether it is checked out.
void SearchBook()
{
    Console.Write("Enter the title of the book to search for: ");
    string title = (Console.ReadLine() ?? "").Trim();

    if (title == "")
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    // Remember the stored spelling and checked-out flag of the first match
    string found;
    bool checkedOut;
    if (Matches(book1, title)) { found = book1; checkedOut = book1CheckedOut; }
    else if (Matches(book2, title)) { found = book2; checkedOut = book2CheckedOut; }
    else if (Matches(book3, title)) { found = book3; checkedOut = book3CheckedOut; }
    else if (Matches(book4, title)) { found = book4; checkedOut = book4CheckedOut; }
    else if (Matches(book5, title)) { found = book5; checkedOut = book5CheckedOut; }
    else
    {
        Console.WriteLine($"\"{title}\" is not in the collection.");
        return;
    }

    if (checkedOut)
    {
        Console.WriteLine($"\"{found}\" is in the collection but is currently checked out.");
    }
    else
    {
        Console.WriteLine($"\"{found}\" is available.");
    }
}

// Marks a book as checked out, unless it already is.
void CheckOutBook()
{
    Console.Write("Enter the title of the book to check out: ");
    string title = (Console.ReadLine() ?? "").Trim();

    if (title == "")
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    // Find the first matching slot, then set its flag unless it is already set
    string found;
    if (Matches(book1, title))
    {
        found = book1;
        if (book1CheckedOut) { Console.WriteLine($"\"{found}\" is already checked out."); return; }
        book1CheckedOut = true;
    }
    else if (Matches(book2, title))
    {
        found = book2;
        if (book2CheckedOut) { Console.WriteLine($"\"{found}\" is already checked out."); return; }
        book2CheckedOut = true;
    }
    else if (Matches(book3, title))
    {
        found = book3;
        if (book3CheckedOut) { Console.WriteLine($"\"{found}\" is already checked out."); return; }
        book3CheckedOut = true;
    }
    else if (Matches(book4, title))
    {
        found = book4;
        if (book4CheckedOut) { Console.WriteLine($"\"{found}\" is already checked out."); return; }
        book4CheckedOut = true;
    }
    else if (Matches(book5, title))
    {
        found = book5;
        if (book5CheckedOut) { Console.WriteLine($"\"{found}\" is already checked out."); return; }
        book5CheckedOut = true;
    }
    else
    {
        Console.WriteLine($"\"{title}\" was not found in the library.");
        return;
    }
    Console.WriteLine($"\"{found}\" has been checked out.");
}

// Marks a checked-out book as returned.
void CheckInBook()
{
    Console.Write("Enter the title of the book to check in: ");
    string title = (Console.ReadLine() ?? "").Trim();

    if (title == "")
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    // Find the first matching slot, then clear its flag if it is set
    string found;
    if (Matches(book1, title))
    {
        found = book1;
        if (!book1CheckedOut) { Console.WriteLine($"\"{found}\" is not checked out."); return; }
        book1CheckedOut = false;
    }
    else if (Matches(book2, title))
    {
        found = book2;
        if (!book2CheckedOut) { Console.WriteLine($"\"{found}\" is not checked out."); return; }
        book2CheckedOut = false;
    }
    else if (Matches(book3, title))
    {
        found = book3;
        if (!book3CheckedOut) { Console.WriteLine($"\"{found}\" is not checked out."); return; }
        book3CheckedOut = false;
    }
    else if (Matches(book4, title))
    {
        found = book4;
        if (!book4CheckedOut) { Console.WriteLine($"\"{found}\" is not checked out."); return; }
        book4CheckedOut = false;
    }
    else if (Matches(book5, title))
    {
        found = book5;
        if (!book5CheckedOut) { Console.WriteLine($"\"{found}\" is not checked out."); return; }
        book5CheckedOut = false;
    }
    else
    {
        Console.WriteLine($"\"{title}\" was not found in the library.");
        return;
    }
    Console.WriteLine($"\"{found}\" has been checked in.");
}

void DisplayBooks()
{
    int count = CountBooks();
    if (count == 0)
    {
        Console.WriteLine("The library is empty.");
        return;
    }

    Console.WriteLine($"Books in the library ({count}/5):");
    if (book1 != "") Console.WriteLine($"  1. {book1}{(book1CheckedOut ? " (checked out)" : "")}");
    if (book2 != "") Console.WriteLine($"  2. {book2}{(book2CheckedOut ? " (checked out)" : "")}");
    if (book3 != "") Console.WriteLine($"  3. {book3}{(book3CheckedOut ? " (checked out)" : "")}");
    if (book4 != "") Console.WriteLine($"  4. {book4}{(book4CheckedOut ? " (checked out)" : "")}");
    if (book5 != "") Console.WriteLine($"  5. {book5}{(book5CheckedOut ? " (checked out)" : "")}");
    Console.WriteLine($"Checked out: {CountBorrowed()}/{MaxBorrowed}");
}
