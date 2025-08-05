using System;
using System.Threading.Tasks;

class Program
{
    static async Task MakeTeaAsync()
    {
        await BoilWaterAsync();    // Wait for water to boil
        await AddTeaPowder();     // Then add tea
        await PourTea();          // Then pour tea
    }

    static async Task BoilWaterAsync()
    {
        Console.WriteLine("Boiling water...");
        await Task.Delay(3000);  // Simulate 3 sec delay
        Console.WriteLine("Water boiled.");
    }

    static async Task AddTeaPowder()
    {
        Console.WriteLine("Adding Tea...");
    }

    static async Task PourTea()
    {
        Console.WriteLine("Pouring Tea...");
    }

    static async Task Main(string[] args)
    {
        await MakeTeaAsync();  // Wait for the whole process to finish
        Console.WriteLine("Tea is Ready!");
    }
}
