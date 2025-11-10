using System;
using HalloMVC.Models;

namespace HalloMVC.Views
{
    public static class GreetingView
    {
        public static void ShowWelcome()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║   Konsolen-MVC-Beispiel 👋     ║");
            Console.WriteLine("╚════════════════════════════════╝\n");
        }

        public static string GetNameInput()
        {
            Console.Write("Wie heißt du? → ");
            return Console.ReadLine() ?? "Unbekannt";
        }

        public static void ShowGreeting(Person person)
        {
            Console.WriteLine($"\nHallo, {person.Name}! Schön, dass du hier bist.\n");
        }
    }
}
