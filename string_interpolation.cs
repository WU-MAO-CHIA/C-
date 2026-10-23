using System.Globalization;

/*
String interpolation lets you embed expressions directly in a string literal 
by prefixing the literal with $:
*/

double a = 3;
double b = 4;

Console.WriteLine($"Area of the right triangle with legs of {a} and {b} is {0.5 * a * b}");
Console.WriteLine($"Length of the hypotenuse of the right triangle with legs of {a} and {b} is {CalculateHypotenuse(a, b)}");
double CalculateHypotenuse(double leg1, double leg2) => Math.Sqrt(leg1 * leg1 + leg2 * leg2);

/*
Each { } is an interpolation expression. 
C# evaluates the expression, converts the result to a string by calling its ToString() method, 
and substitutes the text into the result. The string interpolation for a null expression is the empty string. 
In most cases, the default conversion produces the output you want, and you don't need to do anything more.


Apply a format string
To control how an expression result is formatted, 
follow the expression with a colon and a standard or custom format string:
{<expression>:<formatString>}
*/

var date = new DateTime(1731, 11, 25);
Console.WriteLine($"On {date:dddd, MMMM dd, yyyy} L. Euler introduced the letter e to denote {Math.E:F5}.");

/*
Set the field width and alignment
To produce aligned output, follow the expression with a comma and a minimum field width. 
Positive widths right-align the value, and negative widths left-align it:
{<expression>,<width>}
*/

var titles = new Dictionary<string, string>()
{
    ["Doyle, Arthur Conan"] = "Hound of the Baskervilles, The",
    ["London, Jack"] = "Call of the Wild, The",
    ["Shakespeare, William"] = "Tempest, The"
};

Console.WriteLine("Author and Title List");
Console.WriteLine();
Console.WriteLine($"|{"Author", -25}|{"Title",30}|");
foreach(var title in titles)
{
    Console.WriteLine($"|{title.Key,-25}|{title.Value,30}|");
}
//If the formatted value is longer than the requested width, C# ignores the width and emits the full value.
/*
Escape braces and use escape sequences
Interpolated strings support the same escape sequences as ordinary string literals. 
To include a literal { or } character in the result, double it ({{ or }})

For paths and other strings that contain backslashes, 
prefer an interpolated raw string literal ($"""...""") over 
the older verbatim form ($@"..."). Raw string literals don't process escape sequences, so backslashes appear as-is:
*/

int[] xs = [1, 2, 7, 9];
int[] ys = [7, 9, 12];
Console.WriteLine($"Find the intersection of the {{{string.Join(", ", xs)}}} and {{{string.Join(", ", ys)}}} sets.");
// => Find the intersection of the {1, 2, 7, 9} and {7, 9, 12} sets.

var userName = "Jane";
var stringWithEscapes = $"C:\\Users\\{userName}\\Documents";
var rawInterpolated = $"""C:\Users\{userName}\Documents""";
Console.WriteLine(stringWithEscapes);
Console.WriteLine(rawInterpolated);

/*
Use a conditional expression
The colon has special meaning inside an interpolation expression, so wrap a conditional expression in parentheses:
*/

var rand = new Random(43);
for (int i = 0; i< 3; i++)
{
    Console.WriteLine($"Coin flip: {(rand.NextDouble() < 0.5 ? "heads" : "tails")}");
}

/*
Span an expression across multiple lines
For better readability, 
break long interpolation expressions across multiple lines. Multi-line interpolation expressions are available since C# 11. 
The following example adds newlines between the { and } characters to separate the interpolated expressions from the literal text:
*/

int[] numbers= [3, 1, 4, 1, 5, 9, 2, 6];
Console.WriteLine($"Total: {
    numbers.Sum()
    }, average: {numbers.Average():F2}.");

/*
Build constant strings
You can build constant interpolated strings when every interpolated expression is a constant string value. That makes it usable for attribute arguments, switch patterns, 
and other contexts that require compile-time constants:
*/

const string Audience = "Tom";
const string Greeting = $"Hello, {Audience}";
Console.WriteLine(Greeting);

/*
Format with a specific culture
By default, an interpolated string formats values using CultureInfo.CurrentCulture, 
which affects date, number, and currency representations. For deterministic output, pass an explicit culture to String.Create(IFormatProvider, DefaultInterpolatedStringHandler):
*/

CultureInfo[] cultures =
[
    CultureInfo.GetCultureInfo("en-US"),
    CultureInfo.GetCultureInfo("en-GB"),
    CultureInfo.GetCultureInfo("nl-NL"),
    CultureInfo.GetCultureInfo("zh-TW"),
    CultureInfo.InvariantCulture
];

var sampleDate = new DateTime(2026, 5, 21, 12, 35, 31);
var number = 31_415_926.536;
foreach (var culture in cultures)
{
    var cultureSpecificMessage = string.Create(culture, $"{sampleDate,23}{number,20:N3}");
    Console.WriteLine($"{culture.Name,-10}{cultureSpecificMessage}");
}

var timestamp = new DateTime(2026, 5, 21, 15, 46, 24);
string message = string.Create(CultureInfo.InvariantCulture, $"Date and time in invariant culture: {timestamp}");
Console.WriteLine(message);