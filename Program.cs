// Using a record struct (value type)
public readonly record struct CompanyHandle(string Value);

// Using a class (reference type)
public class CompanyHandleClass
{
    public string Value { get; init; }
    public CompanyHandleClass(string value) => Value = value;
}

public class Demo
{
    public static void Main()
    {
        // Value type 
        var handle1 = new CompanyHandle("abc");
        var handle2 = handle1; // copy by value
        handle2 = new CompanyHandle("xyz");

        Console.WriteLine(handle1.Value); 
        Console.WriteLine(handle2.Value); 

        // Reference type 
        var class1 = new CompanyHandleClass("abc");
        var class2 = class1; // copy by reference
        class2 = new CompanyHandleClass("xyz");

        Console.WriteLine(class1.Value); 
        Console.WriteLine(class2.Value); 

        // Equality differences
        var handleA = new CompanyHandle("abc");
        var handleB = new CompanyHandle("abc");
        Console.WriteLine(handleA == handleB); // True (records compare by value)

        var classA = new CompanyHandleClass("abc");
        var classB = new CompanyHandleClass("abc");
        Console.WriteLine(classA == classB); // False (classes compare by reference)
    }
}

