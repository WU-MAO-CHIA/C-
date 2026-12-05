/*
The String class includes methods that answer two everyday questions:

Does this string contain that text? — use Contains, StartsWith, or EndsWith.
Where does that text occur? — use IndexOf or LastIndexOf.
More complex search and replacement algorithms can be built using regular expressions. For more information on regular expressions and other string operations, see the language reference article on String operations.

Check whether a string contains text
Use Contains, StartsWith, or EndsWith to test for the presence of a substring:
*/

string factMessage = "Extension methods have all the capabilities of regular static methods.";
Console.WriteLine($"\"{factMessage}\"");
Console.WriteLine($"{factMessage}");

// Default comparisons are case sensitive.
bool containsSearchResult = factMessage.Contains("extension");
Console.WriteLine($"""Contains "extension" ? {containsSearchResult}""");

// For user-facing searches, pass a StringComparison value to control case and culture.
bool ignoreCaseSearchResult = factMessage.StartsWith("extension", StringComparison.CurrentCultureIgnoreCase);
Console.WriteLine($"""Contains "extension" ? {ignoreCaseSearchResult} (ignoring case)""");

// bool endsWithSearchResult = factMessage.EndsWith(".", StringComparison.Ordinal);
bool endsWithSearchResult = factMessage.EndsWith('.');
Console.WriteLine($"End With '.' ? {endsWithSearchResult}");

/*
These methods default to case-sensitive, ordinal comparison. To accept user input or to ignore case for display text, pass a StringComparison value such as StringComparison.CurrentCultureIgnoreCase or StringComparison.OrdinalIgnoreCase.

When you search for a single character, use the char overload of Contains. It avoids allocating a one-character string and is more direct:
*/

string path = "/usr/local/bin";

bool hasSlash = path.Contains('/');
Console.WriteLine($"Path contains '/' : {hasSlash}");

/*
Locate the position of text
IndexOf returns the zero-based index of the first occurrence of a substring (or character), and LastIndexOf returns the index of the last occurrence. Both return -1 when the search text isn't present. Combine them to extract the text between two markers:
*/

factMessage = "Extension methods have all the capabilities of regular static methods.";
Console.WriteLine($"\"{factMessage}\"");

int first = factMessage.IndexOf("methods") + "methods".Length;
int last = factMessage.LastIndexOf("methods");

string between = factMessage.Substring(first, last - first);

Console.WriteLine($"""Substring between "methods" and "methods": '{between}'""");


// factMessage = "Extension methods have all the capabilities of regular static methods.";

// Console.WriteLine($"\"{factMessage}\"");

// // Extract the text between the first and last occurrence of "methods".
// int first = factMessage.IndexOf("methods") + "methods".Length;
// int last = factMessage.LastIndexOf("methods");
// string between = factMessage[first..last];
// Console.WriteLine($"""Substring between "methods" and "methods": '{between}'""");
// // => "Extension methods have all the capabilities of regular static methods."
// // => Substring between "methods" and "methods": ' have all the capabilities of regular static '