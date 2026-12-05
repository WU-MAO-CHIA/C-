/*
Modify string contents in C#
A C# string is immutable, which means its contents never change after you create it. Every method that appears to modify a string actually returns a new string with the changes, leaving the original intact. The examples in this article store each result in a new variable so you can see both the source and the modified value.

Choose the technique that matches your scenario: replace known text, trim whitespace, remove a span of characters, replace text that matches a pattern, or edit individual characters.
Replace known text
The String.Replace method substitutes every occurrence of one string with another and returns the result as a new string:
*/

using System.Text.RegularExpressions;

string source = "The mountains are behind the clouds today mountains.";

string updated = source.Replace("mountains", "peaks");

Console.WriteLine(source);
Console.WriteLine(updated);

updated = source.Replace(" ", "_");
Console.WriteLine(updated);

/*
Trim whitespace
Use String.Trim, String.TrimStart, and String.TrimEnd to remove leading or trailing whitespace. Each method returns a new string:
*/

source = "    I'm wider than I need to be.      ";
Console.WriteLine($"<{source.Trim()}>");
Console.WriteLine($"<{source.TrimStart()}>");
Console.WriteLine($"<{source.TrimEnd()}>");

/*
Remove a span of characters
The String.Remove method deletes a number of characters starting at an index. Combine it with String.IndexOf to locate the text to remove:
*/

source = "Many mountains are behind many clouds today.";
string toRemove = "many ";

int index = source.IndexOf(toRemove);
string result = index>= 0 ? source.Remove(index, toRemove.Length) : source;

Console.WriteLine(result);

/*
Replace text that matches a pattern
When you need to replace text that follows a pattern rather than an exact string, use regular expressions. The Regex.Replace method accepts a function that computes each replacement, so you can preserve details such as the original capitalization. The pattern the\s matches "the" followed by a whitespace character, which prevents it from matching "there":
*/

source = "The mountains are still there behind THE clouds today.";

// Replace "the" or "The" followed by whitespace, preserving the original case.
// The \s in the pattern keeps "there" from matching.
result = Regex.Replace(
    source,
    """the\s""",
    match => char.IsUpper(match.Value[0]) ? "Many" : "many",
    RegexOptions.IgnoreCase);

Console.WriteLine(result);

/*
Modify individual characters
To change characters by position, copy the string into a Span<T> of characters, modify the span, and then build a new string from it. The following example finds the word "fox" and replaces it with "cat":
*/

string phrase = "The quick brown fox jumps over the fence.";

// A string is immutable, so copy it into a Span<char> to edit in place.
Span<char> characters = stackalloc char[phrase.Length];
phrase.CopyTo(characters);
index = phrase.IndexOf("fox");

if (index != -1)
{
    characters[index] = 'c';
    characters[index + 1] = 'a';
    characters[index + 2] = 't';   
}

// Build a new string from the modified characters.
updated = new string(characters);
Console.WriteLine(updated);
// => The quick brown cat jumps over the fence.