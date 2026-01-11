using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CarDealership
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool shouldRun = true;
            string path = Path.Combine(Directory.GetCurrentDirectory(), "data.json");

            List<Vehicle> vehicles = new List<Vehicle>();

            // ===== ODCZYT JSON =====
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);

                var cars = JsonSerializer.Deserialize<List<Car>>(json);
                if (cars != null)
                {
                    vehicles = cars.Cast<Vehicle>().ToList();
                }
            }

            while (shouldRun)
            {
                ShowMenu();
                char option = Console.ReadKey().KeyChar;
                Console.Clear();

                switch (option)
                {
                    case '1': // lista pojazdów
                        if (vehicles.Count == 0)
                        {
                            Console.WriteLine("Komis jest pusty.");
                        }
                        else
                        {
                            foreach (var v in vehicles)
                                v.ShowShortInfo();
                        }
                        break;
                        
                    case '3': // dodaj pojazd
                        AddCar(vehicles);
                        break;
                    case '2': // wyświetl informacje o pojeździe
                        Console.Write("Podaj ID pojazdu: ");

                        if (int.TryParse(Console.ReadLine(), out int idToShow))
                        {
                            var vehicle = vehicles.FirstOrDefault(v => v.Id == idToShow);

                            if (vehicle != null)
                            {
                                vehicle.ShowFullInfo();
                            }
                            else
                            {
                                Console.WriteLine("Nie znaleziono pojazdu o podanym ID.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Niepoprawne ID.");
                        }
                        break;


                    case '4': // usuń pojazd
                        Console.Write("Podaj ID pojazdu do usunięcia: ");
                        if (int.TryParse(Console.ReadLine(), out int idToRemove))
                        {
                            var vehicle = vehicles.FirstOrDefault(v => v.Id == idToRemove);
                            if (vehicle != null)
                            {
                                vehicles.Remove(vehicle);
                                Console.WriteLine("Pojazd usunięty z komisu.");
                            }
                            else
                                Console.WriteLine("Nie znaleziono pojazdu.");
                        }
                        else
                            Console.WriteLine("Niepoprawne ID.");
                        break;

                    case '5': // zmień kolor
                        Console.Write("Podaj ID pojazdu: ");
                        if (int.TryParse(Console.ReadLine(), out int idToChange))
                        {
                            var vehicle = vehicles.FirstOrDefault(v => v.Id == idToChange);
                            if (vehicle != null)
                            {
                                Console.Write("Podaj nowy kolor auta: ");
                                vehicle.Color = Console.ReadLine();
                                Console.WriteLine("Kolor pojazdu został zmieniony.");
                            }
                            else
                                Console.WriteLine("Nie znaleziono pojazdu.");
                        }
                        else
                            Console.WriteLine("Niepoprawne ID.");
                        break;

                    case '0': // wyjście + zapis
                        Console.WriteLine("Zamykanie aplikacji...");

                        var carsToSave = vehicles.OfType<Car>().ToList();

                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true
                        };

                        string jsonToSave = JsonSerializer.Serialize(carsToSave, options);
                        File.WriteAllText(path, jsonToSave);

                        shouldRun = false;
                        break;

                    default:
                        Console.WriteLine("Nieznana opcja.");
                        break;
                }

                if (shouldRun)
                {
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
        static void AddCar(List<Vehicle> vehicles)
        {
            int newId = vehicles.Count == 0 ? 0 : vehicles.Max(v => v.Id) + 1;

            Console.Write("Podaj model auta: ");
            string model = Console.ReadLine();

            Console.Write("Podaj rok produkcji: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Niepoprawny rok.");
                return;
            }

            Console.Write("Podaj kolor auta: ");
            string color = Console.ReadLine();

            vehicles.Add(new Car(newId, model, year, color));
            Console.WriteLine($"Dodano auto z ID {newId}.");
        }


        static void ShowMenu()
        {
            Console.WriteLine("=== KOMIS POJAZDÓW ===");
            Console.WriteLine("1. Lista pojazdów");
            Console.WriteLine("2. Wyświetl informacje o pojeździe");
            Console.WriteLine("3. Dodaj pojazd");
            Console.WriteLine("4. Usuń pojazd z komisu");
            Console.WriteLine("5. Zmień kolor pojazdu");
            Console.WriteLine("0. Wyjście");
            Console.Write("Wybierz opcję: ");
        }
    }
}
