/*
Concatenate string literals
When you concatenate string literals or constants with +, the compiler joins them at compile time. Splitting a long literal across several lines improves readability in source without any run-time cost:
*/

using System.Text;

string message = 
    "This is the first sentence of a longer message." + 
    "This is the second setence.";

Console.WriteLine(message);

/*
Use the + and += operators
To combine string variables, use the + operator to produce a new string, or += to append to an existing one. The + operator is intuitive, and the compiler copies the string content only once even when you chain several operators in a single expression:
*/

string name = "Alex";
string day = "Monday";

string greeting = "Hello " + name + ". Today is " + day + ".";
Console.WriteLine(greeting);

greeting += " How are you?";
Console.WriteLine(greeting);

/*
Use string interpolation
To embed computed expressions in a string, prefer string interpolation over positional placeholders like the {0} and {1} tokens that String.Format inherits from C-style formatting. Interpolation places each expression inline where its value appears, so the result string stays readable and you can't misalign an argument:
*/

greeting = $"Hello {name}. Today is {day}.";
Console.WriteLine(greeting);

/*
Join a collection of strings
To combine the elements of a collection, use String.Concat to join them with no separator, or String.Join to place a separator between each element:
*/

string[] words = ["The", "quick", "brown", "fox"];

string runTogether = string.Concat(words);
Console.WriteLine(runTogether);

string sentence = string.Join(' ', words);
Console.WriteLine(sentence);

/*
Build a string in a loop
Each + or += operation creates a new string, because strings are immutable. When you append many pieces in a loop, that allocation adds up. The StringBuilder class builds the result in a single buffer instead:
*/

var builder = new StringBuilder();

for (int i = 1; i <= 3; i++)
{
    builder.AppendJoin(' ',$"Line {i}");
}

Console.Write(builder.ToString());

// Console.WriteLine(builder.ToString());