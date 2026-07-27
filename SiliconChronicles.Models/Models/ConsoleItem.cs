namespace SiliconChronicles.Models.Models
{
    public class ConsoleItem : FactItem
    {
        public string Manufacturer { get; set; } = string.Empty;
        public int YearReleased { get; set; }
        public int Generation { get; set; } // Console generation (e.g., 3rd, 4th, 5th gen)
        public int ProcessorBits { get; set; } // bits (e.g., 8, 16, 32, 64)
        public double ProcessorSpeed { get; set; } // MHz or GHz
        public string ProcessorSpeedUnit { get; set; } = "MHz"; // "MHz" or "GHz"
        public int RAM { get; set; } // in KB or MB
        public string RAMUnit { get; set; } = "KB"; // "KB", "MB", or "GB"
        public string Graphics { get; set; } = string.Empty; // Graphics capabilities description
        public int MaxColors { get; set; } // Maximum colors displayable
        public string Resolution { get; set; } = string.Empty; // Display resolution (e.g., "256x224")
        public string StorageMedia { get; set; } = string.Empty; // Cartridge, CD, DVD, Blu-ray, etc.
        public decimal Price { get; set; } // Launch price in USD
        public int UnitsSold { get; set; } // Total units sold (in millions for easier numbers)
        public string[] NotableGames { get; set; } = Array.Empty<string>(); // Notable/launch titles
    }
}
