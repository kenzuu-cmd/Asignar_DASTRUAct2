using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2_Dastru_
{
    class MunicipalitiesofCebu
    {
        public string MunicipalityName { get; set; }
        public int Population { get; set; }

        public MunicipalitiesofCebu(string municipalityName, int population)
        {
            MunicipalityName = municipalityName;
            Population = population;
        }

        // This method should be virtual to allow overriding in derived classes
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Municipality: {MunicipalityName}");
            Console.WriteLine($"Population: {Population}");
        }
    }

    class Barangay : MunicipalitiesofCebu
    {
        public string BarangayName { get; set; }

        public Barangay(string municipalityName, int population, string barangayName)
            : base(municipalityName, population)
        {
            BarangayName = barangayName;
        }

        // Override DisplayInfo to show barangay details
        public override void DisplayInfo()
        {
            Console.WriteLine($"Municipality: {MunicipalityName}");
            Console.WriteLine($"Barangay: {BarangayName}");
            Console.WriteLine($"Population: {Population}");
            Console.WriteLine();
        }
    }
}
