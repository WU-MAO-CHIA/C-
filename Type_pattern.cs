/*
A type pattern is applied to an input expression. C# evaluates the expression, then tests whether the resulting value is non-null and its run-time type is compatible with the specified type. A type pattern reports only whether the type test succeeds. It doesn't declare a variable.
In a delivery system, IRouteStop is a capability contract for destinations accepted by route planning. CanRoute tests whether the evaluated destination has that capability, and its Boolean result determines whether the destination enters the route-planning workflow. The workflow needs only a yes-or-no answer and doesn't read any route-stop members, so a type pattern without a captured variable fits.
*/


using System.Security.Cryptography;

static bool CanRoute(object? destination) =>
    destination is IRouteStop;


/*
The input expression is destination, and IRouteStop is the type being tested. Choose a type pattern when the answer is only yes or no. If the matching branch needs to read an address or call another member through IRouteStop, choose a declaration pattern instead so the branch has a variable of that type.
Match classes and interfaces
In the delivery system, IRouteStop defines the capability contract for route-planning destinations, while RouteStop is a base class that provides common route-stop data and implementation. ExpressRouteStop is a specialized class derived from RouteStop. The example tests one evaluated value so its output can demonstrate all three compatible types. Each test needs only a Boolean result, so no captured variable is needed.
*/

static void ShowCompatibility()
{
    object destination = new ExpressRouteStop("8 Oak Avenue");

    Console.WriteLine($"Exact class: {destination is ExpressRouteStop}");
    Console.WriteLine($"Base class: {destination is RouteStop}");
    Console.WriteLine($"Interface: {destination is IRouteStop}");
}


ShowCompatibility();

/*
The evaluated value is an ExpressRouteStop. The output shows that it matches its exact class, its RouteStop base class, and the IRouteStop interface that RouteStop implements.
Route several types
In a support system, SupportRequest is the base class for specialized request classes such as PasswordResetRequest and BillingQuestion. A switch arm pairs a pattern with the result to return when that pattern matches. Each arm returns the name of a processing queue, and the final arm provides a fallback queue for other evaluated values. The selected queue depends only on the run-time type of the evaluated value, so type patterns fit because no request member is read.
*/

static string RouteRequest(object request) =>
    request switch
    {
        PasswordResetRequest => "Identity queue",
        BillingQuestion => "Billing queue",
        SupportRequest => "General support queue",
        _ => "Intake queue"
    };

/*
Each arm answers a type question and returns the queue that handles that request. If an arm needs to read request members, use a declaration pattern to capture the matching value in a variable.

Switch arms are considered from top to bottom. Put a specialized class before its base class. Otherwise, the base-class arm can match every instance of the specialized class, which makes the later arm unreachable.

Exhaustive matching with closed hierarchies
Starting in C# 15 (.NET 11), declaring `public closed class Shape;` lets the compiler check exhaustiveness from the direct subtypes in the same assembly. The runnable example below uses an abstract base class and a fallback discard arm (_) for .NET 10.
*/


static double CalculateArea(Shape shape) => shape switch
{
    Circle c => Math.PI * c.Radius * c.Radius,
    Rectangle r => r.Width * r.Height,
    _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "Unsupported shape type.")
};

Circle c = new(radius: 2);
Console.WriteLine(CalculateArea(c));

Rectangle r = new(width: 2, height: 5);
Console.WriteLine(CalculateArea(r));


/*
The closed modifier applies to direct derivation. If all direct subtypes are sealed, the hierarchy is closed to all further derivation. If a direct subtype isn't sealed, derived leaf types can be declared, but an arm matching the direct subtype also matches any of its derived subtypes.

Adding a new direct subtype to a closed hierarchy is both a source and binary breaking change for consuming code:

Compile time: When dependent code is recompiled against the updated hierarchy, the compiler issues a warning for any switch expression that no longer covers all direct subtypes.
Runtime: If dependent code is run without being recompiled, any unhandled direct subtype that reaches an impacted switch expression throws a SwitchExpressionException at run time.
*/

/*
Optional: use a type parameter as the tested type
This optional example builds on generic types and methods. A type parameter such as TRequest is a placeholder for a type that the caller supplies. An incoming-request batch can contain several request types, and the caller supplies ConfidentialRequest to test whether any request requires confidential handling. The Boolean result selects confidential handling for the entire batch and produces a visible status message. A type pattern with a type parameter fits because only the existence of a matching request matters, so the matching object doesn't need to be retained.
*/

static void ShowConfidentialBatchHandling()
{
    object[] incomingRequests = [new BillingQuestion(), new ConfidentialRequest()];
    bool requiresConfidentialHandling =  
        ContainsRequestOfType<ConfidentialRequest>(incomingRequests);
    
    Console.WriteLine(requiresConfidentialHandling
        ? "Send the entire batch to confidential handling."
        : "Send the batch to standard handling.");
}

static bool ContainsRequestOfType<TRequest>(IEnumerable<object> requests)
{
    foreach (object request in requests)
    {
        if (request is TRequest)
        {
            return true;
        }
    }

    return false;
}

//If the caller needed the matching request itself, a search or filter operation that returns matching items would be more appropriate.

ShowConfidentialBatchHandling();

public abstract class Shape { }

public sealed class Circle(double radius) : Shape
{
    public double Radius { get; } = radius;
}

public sealed class Rectangle(double width, double height) : Shape
{
    public double Width { get; } = width;
    public double Height { get; } = height;
}

class SupportRequest { }
sealed class PasswordResetRequest : SupportRequest { }
sealed class BillingQuestion : SupportRequest { }
sealed class ConfidentialRequest : SupportRequest { }



interface IRouteStop { };

abstract class RouteStop(string street) : IRouteStop
{
    public string Street { get; } = street;
    public string GetDisplayName() => Street;
}

sealed class ExpressRouteStop(string street) : RouteStop(street)
{
}

