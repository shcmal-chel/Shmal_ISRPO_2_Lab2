using System.Runtime.Intrinsics.Arm;

namespace Program;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your name:");
        string? name = Console.ReadLine();
        System.Console.WriteLine($"Hello, {name}");
        System.Console.WriteLine("How are you?");
        System.Console.WriteLine(1+1);
    }
}
