/*
Property and positional patterns both test parts of a value. The difference is how they identify those parts:

A property pattern names the properties or fields to test.
A positional pattern identifies values by their order.
A deconstruction exposes an ordered set of component values. A tuple already has an element order; see deconstruct tuples. For another type, a Deconstruct method defines which component values are exposed and their order.

Compare names and positions
The following property pattern tests two named properties of a weather reading, with temperature values in degrees Celsius:
*/

static bool IsHotAndHumid(WeatherReading reading) =>
    reading is { TemperatureC: > 30, HumidityPercent: > 70};



//The following positional pattern tests a signal value followed by a Boolean value:

static string GetCrossingInstruction(
    PedestrianSignal signal, bool crossingIsClear) =>
    (signal, crossingIsClear) switch
    {
        (PedestrianSignal.Walk, true) => "Cross now",
        (PedestrianSignal.Walk, false) => "Wait for the crossing to clear",
        _ => "Wait for the walk signal"
    };

WeatherReading r = new(TemperatureC: 40, HumidityPercent: 100);
Console.WriteLine(IsHotAndHumid(r));

Console.WriteLine(GetCrossingInstruction(PedestrianSignal.Walk, true));

/*
The property pattern identifies its inputs by the names TemperatureC and HumidityPercent. The crossing code creates a tuple from the separate signal and crossingIsClear values. The tuple pattern then identifies those values by order: signal first and crossingIsClear second. A positional pattern is a strong fit because this newly created tuple has only two values, and their order has a clear meaning in the crossing decision.

Choose a property pattern when member names help explain the test. Property patterns are usually clearer for classes, structs, and records. Choose a positional pattern when order already gives the values an obvious meaning. Positional patterns are most useful with tuples, which combine multiple related values into one value with a fixed order.

Follow nested inputs in recursive patterns
Property and positional patterns are recursive patterns: They apply another pattern to each property, field, or position they select. The selected value becomes the input to that nested pattern.

In IsHotAndHumid, the reading expression is the input to the property pattern. C# evaluates that expression before matching. The pattern gets two values from the resulting object:

The relational pattern > 30 tests the value of TemperatureC.
The relational pattern > 70 tests the value of HumidityPercent.
An outer type test is optional, and recursive pattern clauses can be empty. For example, the empty property pattern { } matches any non-null evaluated value.

Property and positional patterns match only non-null evaluated values. When null is part of the input domain, choose a recursive pattern that checks for a non-null value first:
*/

static string DescribeNullableInput(object? value)
{
    if (value is not { } nonNullValue)
    {
        return "No value";
    }

    return nonNullValue switch
    {
        DateTime => "Date",
        string => "Text",
        _ => "Another Type"
    };
}

Console.WriteLine(DescribeNullableInput(null));
Console.WriteLine(DescribeNullableInput("123"));

/*
The input expression is value. C# evaluates it, and the { } property pattern tests the resulting value for non-null before assigning it to nonNullValue. The following switch expression can then test multiple possible runtime types. Its DateTime and string type patterns have no designation because the method only needs to identify each type, not capture its value.

When recursive pattern clauses contain nested patterns, each selected property, field, or position becomes the input to its nested pattern.

You can add a type test before the braces when the input expression can produce different types. You can also use a member path to test a nested property:

*/

static string DescribeDate(object? value) =>
    value switch
    {
        DateTime{ Date.DayOfWeek: DayOfWeek.Saturday or DayOfWeek.Sunday} => "Weekend date",
        DateTime => "Weekday date",
        null => "No date",
        _ => "Not a date"
    };

DateTime fri = new(2026, 12, 18);
DateTime sat = new(2026, 12, 19);

Console.WriteLine(DescribeDate(fri));
Console.WriteLine(DescribeDate(sat));
Console.WriteLine(DescribeDate("123"));
Console.WriteLine(DescribeDate(null));

/*
value is the input expression. C# first evaluates it and tests whether the resulting value is a DateTime. The Date property value then becomes the input for the DayOfWeek member access. Finally, the DayOfWeek value becomes the input to the logical pattern that tests two constants. Matching succeeds when the outer value has the specified type and every object needed along the member path is non-null.

Compare patterns with branching statements
The earlier DescribeDate method expresses four results as patterns:
*/

static string DescribeDateWithBranches(object? value)
{
    if (value is DateTime date)
    {
        if (date.DayOfWeek == DayOfWeek.Saturday ||
            date.DayOfWeek == DayOfWeek.Sunday)
        {
            return "Weekend date";
        }

        return "Weekday date";
    }

    if (value is null)
    {
        return "No date";
    }

    return "Not a date";
}

//The pattern-based version keeps the possible results together when several branches test a value's type and shape. The imperative version makes each test and return step explicit. For one condition, either form might look similar. As the number of related branches grows, patterns can make the alternatives easier to compare.

enum PedestrianSignal
{
    Stop,
    Walk
}

sealed record WeatherReading (int TemperatureC, int HumidityPercent);
