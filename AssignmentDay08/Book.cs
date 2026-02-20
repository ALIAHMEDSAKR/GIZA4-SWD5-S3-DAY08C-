namespace AssignmentDay08
{
    /*
     Here is the direct answer to your conceptual question, followed by a C# demonstration showing how to write clean, senior-level overloaded constructors.

        How does constructor overloading improve class usability?
        Constructor overloading dramatically improves class usability by offering flexibility and convenience to the developers consuming your class.

        When you provide multiple constructors, you allow an object to be instantiated based on the exact context and data available at that specific moment in the code.
     */

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        // 1. DEFAULT CONSTRUCTOR
        // Uses 'this' to chain to the two-parameter constructor, providing default strings.
        public Book() : this("Unknown Title", "Unknown Author")
        {
            Console.WriteLine("-> Default constructor called.");
        }

        // 2. ONE-PARAMETER CONSTRUCTOR (Title only)
        // Chains to the master constructor, providing a default for the author.
        public Book(string title) : this(title, "Unknown Author")
        {
            Console.WriteLine("-> One-parameter constructor called.");
        }

        // 3. TWO-PARAMETER CONSTRUCTOR (Master Constructor)
        // This is the ONLY constructor that actually sets the properties.
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            Console.WriteLine("-> Two-parameter (Master) constructor called.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Book Info: '{Title}' by {Author}\n");
        }
    }
}


