using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2_Dastru_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //KENJI L. ASIGNAR IT402P
            // Convert your program in Activity 1 into Object-Oriented Programming Approach. Make sure the Class objects will be stored and accessed using an Array. Then, display the details of all objects.
            // Your program must anticipate incorrect entries and other constraints from the user entry. (OPTIONAL)

            int count;

            // Validate number of entries
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Enter number of barangays: ");
                if (int.TryParse(Console.ReadLine(), out count) && count > 0)
                    break;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid input. Enter a number.\n");
            }

            // Array of BASE CLASS
            MunicipalitiesofCebu[] municipalities = new MunicipalitiesofCebu[count];

            for (int i = 0; i < count; i++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"\n––– Entry {i + 1} –––");

                string municipalityName;
                string barangayName;
                int population;

                // Municipality name validation
                do
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("Enter Municipality Name: ");
                    municipalityName = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(municipalityName));

                // Barangay name validation
                do
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("Enter Barangay Name: ");
                    barangayName = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(barangayName));

                // Population validation
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("Enter Population: ");
                    if (int.TryParse(Console.ReadLine(), out population) && population > 0)
                        break;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid population. Please enter a number.");
                }

                // Store derived object in base class array (POLYMORPHISM)
                municipalities[i] = new Barangay(
                    municipalityName,
                    population,
                    barangayName
                );
            }

            // Display all objects
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n===== BARANGAY LIST =====\n");
            foreach (MunicipalitiesofCebu m in municipalities)
            {
                m.DisplayInfo();
            }

            Console.ReadKey();
        }
    }
}
