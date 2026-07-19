using SiliconChronicles.Models.Models;
using SiliconChronicles.Models.Enums;
using SiliconChronicles.Models.Models;

namespace SiliconChronicles.BusinessLogic.Data
{
    public class YearData
    {
        public int Year { get; set; }
        public List<ComputerItem> Computers { get; set; } = [];
        public List<FactItem> Facts { get; set; } = [];
    }

    public static class ComputerHistoryData
    {
        public static Dictionary<int, YearData> GetHistoryByYear()
        {
            return new Dictionary<int, YearData>
            {
                {
                    1945, new YearData
                    {
                        Year = 1945,
                        Computers = new List<ComputerItem>
                        {
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "ENIAC",
                                Description = "ENIAC (Electronic Numerical Integrator and Computer) was the first general-purpose electronic digital computer. Built in 1945, it weighed 30 tons and occupied 1,800 square feet. It could perform 5,000 additions per second.",
                                WordSize = 10,
                                ClockSpeed = 100,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 0, // No RAM, used only accumulators
                                OperationsPerSecond = 5000,
                                YearIntroduced = 1945,
                                NumberSystem = NumberSystem.Decimal
                            }
                        },
                        Facts =
                        [
                            new FactItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Von Neumann Architecture",
                                Description = "John von Neumann developed the concept of stored-program computers, where programs and data are stored in the same memory. This architecture became the foundation for modern computers and is still used today."
                            }
                        ]
                    }
                },
                {
                    1947, new YearData {
                        Facts = new List<FactItem>
                        {
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "Transistor Invention",
                                Description = "The transistor was invented in 1947 at Bell Labs by John Bardeen, Walter Brattain, and William Shockley, revolutionizing electronics and paving the way for modern computing."
                            },
                        }
                    }
                },
                {
                    1950, new YearData
                    {
                        Year = 1950,
                        Computers = new List<ComputerItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "UNIVAC I",
                                Description = "UNIVAC I (Universal Automatic Computer I) was the first commercial computer produced in the United States. Delivered in 1951, it gained fame by correctly predicting Eisenhower's victory in the 1952 presidential election.",
                                WordSize = 12,
                                ClockSpeed = 2.25,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 12,
                                OperationsPerSecond = 1905,
                                YearIntroduced = 1951,
                                NumberSystem = NumberSystem.Decimal
                            }
                        },
                        Facts = new List<FactItem>
                        {
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "Transistor Invention",
                                Description = "The transistor was invented in 1947 at Bell Labs by John Bardeen, Walter Brattain, and William Shockley, revolutionizing electronics and paving the way for modern computing."
                            },
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "First Compiler",
                                Description = "Grace Hopper developed the first compiler in 1952, which translated human-readable code into machine language, making programming more accessible."
                            }
                        }
                    }
                },
                {
                    1952, new YearData 
                    {
                        Facts = new List<FactItem>
                        {
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "First Compiler",
                                Description = "Grace Hopper developed the first compiler in 1952, which translated human-readable code into machine language, making programming more accessible."
                            }
                        }
                    }
                }
            };
        }

        public static Dictionary<int, List<ComputerItem>> GetComputersByYear()
        {
            var historyData = GetHistoryByYear();
            return historyData.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Computers
            );
        }
    }
}
