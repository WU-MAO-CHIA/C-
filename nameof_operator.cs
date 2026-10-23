/*
The nameof operator returns the textual identifier of a symbol, such as a variable, parameter, type, member, or namespace, as a compile-time string constant. Anywhere you'd otherwise hardcode an identifier as a string, use nameof: the compiler verifies that the symbol exists, and rename refactorings update the result automatically.

What nameof returns
nameof evaluates to the final identifier in its operand. It runs at compile time and has no runtime cost.
*/

// nameof produces the textual identifier of a symbol at compile time.
// Console.WriteLine(nameof(Customer));        // Customer
// Console.WriteLine(nameof(Customer.Name));   // Name

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

var customer = new Customer("Ada");
Console.WriteLine(nameof(customer));        // customer
Console.WriteLine(nameof(customer.Name));   // Name

/*
The operand can also be a qualified expression, one that uses the dot operator to navigate from a containing scope to a member, such as customer.Name, System.Console, or List<int>.Enumerator. In that case, only the last identifier is captured: nameof(customer.Name) returns "Name", not "customer.Name".

Argument validation
The classic use is producing the parameter name in a thrown exception. Pass nameof(parameter) instead of the literal string "parameter" so a future rename can't leave the message lying:
*/
try
{
    Greet("");
}
catch (ArgumentException ex)
{
    // The exception's ParamName is the literal "name", produced by nameof at compile time.
    Console.WriteLine($"{ex.ParamName}: {ex.Message}");
}

void Greet(string name)
{
    if (string.IsNullOrWhiteSpace(name))
    {
        throw new ArgumentException("Name must be non-empty.", nameof(name));
    }
    Console.WriteLine($"Hello, {name}!");
}

/*
For null checks specifically, prefer using exception helpers. These helpers, such as ThrowIfNull, capture the argument's name automatically through CallerArgumentExpressionAttribute, so a separate nameof isn't needed:
*/

Customer? maybeCustomer = null;

try
{
    Save(maybeCustomer);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(ex.ParamName);
}

void Save(Customer? customer)
{
    ArgumentNullException.ThrowIfNull(customer);
}

/*
Use nameof for the cases the helpers don't cover: ArgumentException, ArgumentOutOfRangeException (when validating something other than a single argument), and other guard messages.

Property change notifications
Types that implement INotifyPropertyChanged raise an event whose payload includes the changed property's name. Hardcoding the name as a string creates a silent bug if the property is renamed and the string isn't. Use nameof instead:
*/

var person = new Person();
person.PropertyChanged += (_, e) => Console.WriteLine($"changed: {e.PropertyName}");

person.Name = "Ada";    // changed: Name
person.Name = "Grace";  // changed: Name


/*
nameof in attribute arguments
nameof is valid inside attribute arguments. The compiler resolves identifiers in the surrounding scope, including the parameters of the method the attribute targets. This is the idiomatic way to refer to a parameter from an attribute such as NotNullIfNotNullAttribute:
*/

// nameof works inside attribute arguments. The compiler resolves the
// identifier even when the attribute targets a method or its parameters.
Console.WriteLine(NormalizeOrNull("  hi  ") ?? "<null>");   // hi
Console.WriteLine(NormalizeOrNull(null) ?? "<null>");        // <null>


[return: NotNullIfNotNull(nameof(input))]
static string? NormalizeOrNull(string? input) => input?.Trim();

/*
If the parameter is renamed, the nameof argument is updated by the same refactoring — the attribute can't fall out of date.

Qualified names
For any qualified expression, nameof returns only the last identifier:
*/

// For a qualified expression, nameof returns only the final identifier.
Console.WriteLine(nameof(System.Collections.Generic.List<int>)); // List
Console.WriteLine(nameof(Customer.Name));                        // Name



record Customer(string Name);

sealed class Person : INotifyPropertyChanged
{
    private string _name = "";
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            OnPropertyChanged(nameof(Name));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}