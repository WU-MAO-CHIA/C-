/*
You compare strings to answer one of two questions: Are these two strings equal? or In what order do these strings sort? C# lets you control two independent factors when you answer either question:

Case sensitivity — whether "Hello" and "hello" are treated as equal.
Comparison kind — ordinal (compare the binary value of each character) or culture-aware (apply the linguistic rules of a culture).
The StringComparison enumeration combines these factors into a single value you pass to comparison methods.

Compare for equality
The String.Equals method and the == operator both perform a case-sensitive, ordinal comparison by default. Ordinal comparison checks the binary value of each character, so it's fast and gives the same result on every machine. You can make your intent explicit by calling the overload that takes a StringComparison value:
*/

string root = @"C:\users";
string root2 = @"C:\Users";

Console.WriteLine(root.Equals(root2));
Console.WriteLine(root == root2);
Console.WriteLine(root.Equals(root2, StringComparison.Ordinal));

Console.WriteLine(string.Equals(root, root2,StringComparison.OrdinalIgnoreCase));

/*
Compare for sort order
To determine sort order rather than equality, use String.Compare. It returns a negative number, zero, or a positive number to indicate whether the first string sorts before, at the same position as, or after the second:
*/

string first = "Avocado";
string second = "Banana";

int order = string.Compare(first, second, StringComparison.Ordinal);
int order2 = string.CompareOrdinal(first, second);
Console.WriteLine(order);
Console.WriteLine(order2);

/*
Compare against constants with pattern matching is or switch
When the value you compare against is a constant, you can use the is operator with a constant pattern as a readable alternative to ==:
*/

string status = "Ready";

if (status is "Ready")
{
    Console.WriteLine("The system is ready.");
}

/*
To compare a string against several constants, use a switch expression. Each arm tests a constant pattern, and the discard pattern (_) handles every value that doesn't match. The next example maps a direction keyword to a travel instruction:
*/

foreach (string heading in new[]  { "North", "South", "East", "West", "NE" })
{
    string instruction = heading switch
    {
        "North" => "Travel due North for 10 km.",
        "South" => "Travel due South for 10 km.",
        "East" => "Travel due East for 10 km.",
        "West" => "Travel due West for 10 km.",
        _ => $"Unknown heading: {heading}",
    };

    Console.WriteLine(instruction);
}

/*A switch expression that tests string constants performs the same case-sensitive, ordinal comparison as ==, so "north" doesn't match the "North" arm.*/

