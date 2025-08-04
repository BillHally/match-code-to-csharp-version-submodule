namespace Shared;

public static class Whatever
{
    public static void WriteAssemblyNameAndCSharpVersion()
    {
        var s =
        #if CSHARP_10
            "C# 10";
        #elif CSHARP_12
            "C# 12";
        #elif CSHARP_13
            "C# 13";
        #endif
        Console.WriteLine($"Executing {System.Reflection.Assembly.GetExecutingAssembly().GetName().Name} called by {System.Reflection.Assembly.GetCallingAssembly().GetName().Name}: {s}");
    }
}
