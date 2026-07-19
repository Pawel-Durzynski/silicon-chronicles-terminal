using SiliconChronicles.Models.Enums;

namespace SiliconChronicles.Models.Models
{
    public class ComputerItem : FactItem
    {
        public int WordSize { get; set; } // bits (e.g., 8, 16, 32, 64)
        public double ClockSpeed { get; set; } // MHz or KHz
        public string ClockSpeedUnit { get; set; } = "KHz"; // "KHz" or "MHz"
        public int MemorySize { get; set; } // in KB
        public int OperationsPerSecond { get; set; } // operations/second
        public int YearIntroduced { get; set; }
        public NumberSystem NumberSystem { get; set; }
    }
}
