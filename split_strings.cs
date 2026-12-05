/*
The String.Split method breaks a string into an array of substrings using one or more separators. It's the simplest way to parse delimited text such as words, CSV-style values, or protocol tokens.

The method has many overloads, but they cover four independent decisions:

Separators: one char, an array of char, one string, or an array of string.
Maximum result count: cap the number of substrings returned.
Empty-entry handling: keep empty substrings (the default) or drop them with StringSplitOptions.RemoveEmptyEntries.
Whitespace handling: trim leading and trailing whitespace from each entry with StringSplitOptions.TrimEntries.
Split a string into words
To split a phrase on whitespace, pass ' ' as the separator:
*/

string phrase = "The quick brown fox jumps over the lazy dog.";
string[] words = phrase.Split(' ');

foreach (var word in words)
{
    Console.WriteLine($"<{word}>");
}

//Iterate the returned array with for to recover the position of each word:

for (int i = 0; i < words.Length; i++)
{
    Console.WriteLine($"Index {i}: <{words[i]}>");
}

//f the input contains repeated instances of the separator character, Split produces empty entries, one for each "gap" between consecutive separators:

phrase = "The quick brown    fox     jumps over the lazy dog.";
words = phrase.Split(' ');

foreach (var word in words)
{
    Console.WriteLine($"<{word}>");
}

//Pass StringSplitOptions.RemoveEmptyEntries to drop those empty entries, as shown later in this article.

words = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries);

foreach (var word in words)
{
    Console.WriteLine($"<{word}>");
}

/*
Split on multiple separator characters
When more than one character can act as a separator, pass them as an array. The following example treats spaces, commas, periods, colons, and tabs all as word boundaries:
*/

char[] delimiters = [' ', ',', '.', ':', '\t'];

string text = "one\ttwo three:four,five six seven";
Console.WriteLine($"Original text: '{text}'");
words = text.Split(delimiters);

Console.WriteLine($"{words.Length} words in text:");
foreach (var word in words)
{
    Console.WriteLine($"<{word}>");
}

//Adjacent separators still produce empty entries:

text = "one\ttwo :,five six seven";
Console.WriteLine($"Original text: '{text}'");
words = text.Split(delimiters);

Console.WriteLine($"{words.Length} words in text:");
foreach (var word in words)
{
    Console.WriteLine($"<{word}>");
}

/*
plit on multicharacter separators
To split on whole-word or multicharacter separators, pass an array of strings. The string-array overloads require a StringSplitOptions value. Use RemoveEmptyEntries when repeated separators would otherwise produce empty results:
*/

string[] seperators = ["<<", "..."];
text = "one<<two......three<four";
Console.WriteLine($"Original text: '{text}'");

words = text.Split(seperators, StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine($"{words.Length} substrings in text:");
foreach (var word in words)
{
    Console.WriteLine(word);
}

/*
Limit how many substrings you get back
Pass a count argument to cap the number of results. The final entry holds everything that's left, including any remaining separators:
*/

phrase = "The quick brown fox jumps over the lazy dog.";
words = phrase.Split(' ', 4, StringSplitOptions.None);

foreach (var word in words)
{
    Console.WriteLine($"<{word}>");
}

/*
Trim whitespace from each entry
StringSplitOptions.TrimEntries strips leading and trailing whitespace from every returned substring. You can combine it with RemoveEmptyEntries for typical CSV-style cleanup:
*/

string numerals = "1, 2, 3, 4, 5, 6, 7, 8, 9, ,10";
string[] trimmed = numerals.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine("Trimmed entries:");
foreach (var word in trimmed)
{
    Console.WriteLine($"<{word}>");
}

string[] untrimmed = numerals.Split(',', StringSplitOptions.None);
Console.WriteLine("Untrimmed entries:");
foreach (var word in untrimmed)
{
    Console.WriteLine($"<{word}>");
}
