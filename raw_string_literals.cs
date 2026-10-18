/*
A raw string literal is delimited by three or more double quotes. 
Inside the delimiters, every character is taken literally. 
Quotes and backslashes don't need escaping, and newlines are preserved as written. 
Use raw strings for any string that contains quotes, 
backslashes, or multiple lines: JSON, XML, SQL, regular expressions, file paths, and code samples.
*/

/*
A literal that contains quotes and backslashes
A regular literal needs escapes for " and \. A verbatim literal still needs "" to embed a quote. 
A raw literal needs neither:
*/

// Same JSON value, three ways:
string regular = "{ \"name\": \"Ada\", \"path\": \"C:\\\\src\" }";
string verbatim = @"{ ""name"": ""Ada"", ""path"": ""C:\\src"" }";
string raw = """{ "name": "Ada", "path": "C:\\src" }""";

Console.WriteLine(regular  == raw);   // True
Console.WriteLine(verbatim == raw);   // True

Console.WriteLine(regular);
Console.WriteLine(verbatim);
Console.WriteLine(raw);

//Each form produces the same string, but the raw version reads exactly like the JSON it represents.
/*
Single-line raw strings
he opening and closing delimiters are each at least three double quotes, 
and the closing delimiter must use the same number of quotes as the opening delimiter. 
The content sits between them on the same line. Quotes and backslashes inside the content are literal:
*/

// A raw string literal starts and ends with at least three quotes.
// Inside, " and \ are literal — no escaping required.
string message = """She said "hi" and left. """;
string regex = """\d{3}-\d{4}""";

Console.WriteLine(message);
Console.WriteLine(regex);


/*
A single-line raw string can't be empty between its delimiters. 
It can end with a double quote, but it can't start with one. 
The compiler treats a leading double quote as an additional opening delimiter character. 
If your content must start with a quote, use a multiline raw string literal instead,
which places the content on its own line where a leading quote is unambiguous.

Multiline raw strings
For multiline content, the opening delimiter ends the line and the closing delimiter starts its own. 
As with single-line raw strings, the delimiter is three or more double quotes, 
and the closing delimiter must use the same number of quotes as the opening one. 
Three quotes is the common case, but you can use four, five, 
or more when the content itself contains a run of """. 
Everything between the two delimiters is the value of the string, exactly as written:
*/

// The opening """ and closing """ each sit on their own line.
// The content between them is the value, exactly as written.

string sql = """
    SELECT id, name
    FORM customers
    WHRE active = 1
""";

Console.WriteLine(sql);

/*
The newline immediately after the opening """ and 
the newline immediately before the closing """ aren't part of the value. 
They're delimiter whitespace. Likewise, 
the compiler strips any whitespace to the left of the closing """ from every content line, 
so you can indent the literal to match its enclosing code block without that indentation appearing in the string. 
The next section covers this rule in detail.


If the content itself contains a run of """, use four or more quotes for the delimiters. 
The delimiter count just has to exceed the longest run of quotes in the content. 
See Raw string literals (language reference) for the full rules.

Indentation: the closing delimiter sets the margin
The column of the closing """ defines a left margin. 
The compiler strips whitespace up to that column from every content line. 
This rule lets you indent the literal to match the surrounding code without polluting the value:
*/

string xml = """
    <order id="42">
        <item>book</item>
    </order>
""";

// First content line begins at column 0 of the value:
Console.WriteLine(xml);

/*
If a content line has fewer leading whitespace characters than the closing delimiter's column, 
the compiler reports an error. Keep all content lines indented at least as much as the closing """.

Raw interpolated strings
Add a $ prefix to a raw string to enable interpolation. 
The expressions in {} holes are evaluated, and their results are inserted into the value:
*/

// A single $ before """ enables interpolation: single { and } mark a hole.
// Inside a single-$ raw string, literal braces aren't allowed — use $$ when
// the content also contains literal { or }.

string name = "Ada";
int score = 95;

string report = $"""
    Player:  {name}
    Score:   {score}
    Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss};
""";

Console.WriteLine(report);

/*
When to choose which literal
Use a raw string literal whenever the content contains quotes, backslashes, or multiple lines. 
The result is shorter to read, easier to paste in or out of, and free of escape-sequence bugs.
Use a regular string literal for short, single-line values without quotes or backslashes such as names, messages, format placeholders.
Use a verbatim string literal (@"...") only when working with existing code that uses them. For new code, raw strings cover every case that verbatim strings cover, with cleaner syntax for embedded quotes.
*/