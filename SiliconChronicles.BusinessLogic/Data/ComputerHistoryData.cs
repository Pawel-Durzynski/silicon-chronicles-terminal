using SiliconChronicles.Models.Models;
using SiliconChronicles.Models.Enums;
using SiliconChronicles.Models.Models;

namespace SiliconChronicles.BusinessLogic.Data
{
    public class YearData
    {
        public int Year { get; set; }
        public List<FactItem> Item { get; set; } = [];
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
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "ENIAC",
                                Description = "ENIAC (Electronic Numerical Integrator and Computer) was the first general-purpose electronic digital computer. Designed by John Mauchly and J. Presper Eckert at the University of Pennsylvania's Moore School of Electrical Engineering, it was built in 1945 for the U.S. Army's Ballistic Research Laboratory. ENIAC weighed 30 tons and occupied 1,800 square feet. It could perform 5,000 additions per second. After their groundbreaking work on ENIAC, Mauchly and Eckert went on to found the Eckert-Mauchly Computer Corporation and developed UNIVAC I, the first commercial computer in the United States.",
                                WordSize = 10,
                                ClockSpeed = 100,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 0, // No RAM, used only accumulators
                                OperationsPerSecond = 5000,
                                YearIntroduced = 1945,
                                NumberSystem = NumberSystem.Decimal
                            },
                            new FactItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Von Neumann Architecture",
                                Description = "John von Neumann developed the concept of stored-program computers, where programs and data are stored in the same memory. This architecture became the foundation for modern computers and is still used today."
                            }
                        }
                    }
                },
                {
                    1947, new YearData {
                        Item = new List<FactItem>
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
                    1951, new YearData
                    {
                        Year = 1951,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "UNIVAC I",
                                Description = "UNIVAC I (Universal Automatic Computer I) was the first commercial computer produced in the United States. Developed by J. Presper Eckert and John Mauchly, it was manufactured by the Eckert-Mauchly Computer Corporation, which was later acquired by Remington Rand in 1950. Delivered in 1951, it gained fame by correctly predicting Eisenhower's victory in the 1952 presidential election. UNIVAC I was based on John von Neumann architecture. In 1955, Remington Rand merged with Sperry Corporation to form Sperry Rand, and the UNIVAC division became a major computer manufacturer. The company later became Sperry Corporation (1978) and eventually merged with Burroughs Corporation in 1986 to form Unisys.",
                                WordSize = 12,
                                ClockSpeed = 2.25,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 12,
                                OperationsPerSecond = 1905,
                                YearIntroduced = 1951,
                                NumberSystem = NumberSystem.Decimal
                            }
                        }
                    }
                },
                {
                    1952, new YearData 
                    {
                        Item = new List<FactItem>
                        {
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "First Compiler",
                                Description = "Grace Hopper developed the first compiler in 1952, which translated human-readable code into machine language, making programming more accessible."
                            },
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "IBM 701",
                                Description = "The IBM 701, also known as the Defense Calculator, was IBM's first commercial scientific computer. It was designed primarily for scientific and military applications during the Cold War era. The 701 used vacuum tubes and Williams tube memory, and it could perform complex calculations much faster than previous machines. Nineteen units were built between 1952 and 1955.",
                                WordSize = 36,
                                ClockSpeed = 16.7,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 72,
                                OperationsPerSecond = 16700,
                                YearIntroduced = 1952,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1958, new YearData 
                    {
                        Year = 1958,
                        Item = new List<FactItem>
                        {
                            new()
                            {
                                Id = Guid.NewGuid(),
                                Name = "Integrated Circuit Invention",
                                Description = "In 1958, the first integrated circuit was invented on a germanium plate by Jack Kilby at Texas Instruments. The following year, Fairchild Semiconductor, led by Robert Noyce, developed the technology for manufacturing integrated circuits on a silicon plate, utilizing the ability to produce transistors, resistors, and conductors in silicon semiconductor. This enabled the manufacturing of circuits in a small piece of silicon, which gave rise to the third generation of computers."
                            }
                        }
                    }
                },
                {
                    1959, new YearData
                    {
                        Year = 1959,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "IBM 7090",
                                Description = "The IBM 7090 was a transistorized version of the IBM 709 and was part of the IBM 7000 series. It was one of the first fully transistorized mainframe computers, marking a significant advancement from vacuum tube technology. The 7090 was widely used for scientific and engineering calculations, and played a crucial role in NASA's space program, including the Mercury and Gemini missions. It was approximately three times faster than the vacuum tube-based 709.",
                                WordSize = 36,
                                ClockSpeed = 2.18,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 144,
                                OperationsPerSecond = 229000,
                                YearIntroduced = 1959,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1960, new YearData
                    {
                        Year = 1960,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "PDP-1",
                                Description = "The PDP-1 (Programmed Data Processor-1) was the first computer in Digital Equipment Corporation's (DEC) PDP series. It was one of the first interactive computers and was notable for its relatively low cost ($120,000) compared to mainframes of the era. The PDP-1 featured a CRT display and was popular in research laboratories and universities. It is famous for being the platform on which the first computer game 'Spacewar!' was developed in 1962 at MIT. The PDP-1's interactive nature and accessibility helped democratize computing and influenced the development of personal computing.",
                                WordSize = 18,
                                ClockSpeed = 200,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 36,
                                OperationsPerSecond = 100000,
                                YearIntroduced = 1960,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1962, new YearData
                    {
                        Year = 1962,
                        Item = new List<FactItem>
                        {
                            new FactItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Spacewar! - First Computer Game",
                                Description = "Spacewar! was created in 1962 by Steve Russell, Martin Graetz, and Wayne Wiitanen at MIT on the PDP-1 computer. It is widely recognized as the first digital computer game designed for computer entertainment rather than academic demonstration. The game featured two spaceships (the 'needle' and the 'wedge') controlled by players, battling each other while navigating around a star's gravitational field. Spacewar! took advantage of the PDP-1's vector display and was spread to other PDP-1 installations, becoming extremely popular in computer research labs. The game's influence was enormous - it inspired the first arcade games, influenced early video game design, and established many gaming concepts still used today (gravity physics, projectile weapons, two-player competition). Spacewar! demonstrated that computers could be used for entertainment and play, not just serious computation, helping to establish the foundation for the video game industry that would emerge in the 1970s."
                            }
                        }
                    }
                },
                {
                    1963, new YearData
                    {
                        Year = 1963,
                        Item = new List<FactItem>
                        {
                            new FactItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "SRAM Semiconductor Memory Invention",
                                Description = "In 1963, Robert Norman at Fairchild Semiconductor invented the first Static Random-Access Memory (SRAM) chip. SRAM uses bistable latching circuitry (flip-flops) to store each bit, making it faster than DRAM but also more expensive and less dense. Unlike DRAM, SRAM does not need to be periodically refreshed. This invention was a major advancement in semiconductor memory technology and SRAM became widely used for cache memory in processors due to its high speed. SRAM's invention was a crucial step in the evolution from magnetic core memory to solid-state semiconductor memory."
                            }
                        }
                    }
                },
                {
                    1964, new YearData
                    {
                        Year = 1964,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "IBM System/360",
                                Description = "The IBM System/360 was a groundbreaking family of mainframe computers announced by IBM on April 7, 1964. It was the first computer family designed to cover a complete range of applications, from small to large, commercial to scientific. The System/360 introduced the concept of computer architecture separate from implementation, allowing different models in the family to run the same software. It used 8-bit bytes and introduced the EBCDIC character encoding. The System/360 was phenomenally successful and remained in production until 1978, establishing IBM's dominance in the mainframe market. The architecture influenced computer design for decades and evolved into the System/370, System/390, and today's IBM Z mainframes.",
                                WordSize = 32,
                                ClockSpeed = 500,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 256,
                                OperationsPerSecond = 375000,
                                YearIntroduced = 1964,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1965, new YearData
                    {
                        Year = 1965,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "PDP-8",
                                Description = "The PDP-8 was a 12-bit minicomputer introduced by Digital Equipment Corporation (DEC) in March 1965. It was one of the first commercially successful minicomputers and is considered a landmark in computer history. Priced at $18,000, it was affordable enough for smaller organizations and laboratories, democratizing access to computing. The PDP-8 was compact enough to fit on a desktop and used only about 10 circuit boards. It became wildly popular, with over 50,000 units sold, making it one of the best-selling computers of its era. The PDP-8 pioneered the minicomputer revolution and influenced the design of subsequent small computers. It remained in production in various models until 1990.",
                                WordSize = 12,
                                ClockSpeed = 1.5,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 4,
                                OperationsPerSecond = 333000,
                                YearIntroduced = 1965,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1968, new YearData
                    {
                        Year = 1968,
                        Item = new List<FactItem>
                        {
                            new FactItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel Corporation Founded",
                                Description = "Intel Corporation was founded on July 18, 1968, by Gordon Moore and Robert Noyce, who left Fairchild Semiconductor to start their own company. They were soon joined by Andrew Grove. The company's original name was 'Moore Noyce', but they quickly changed it to Intel, short for 'Integrated Electronics'. Intel initially focused on semiconductor memory products, developing SRAM and DRAM chips. The company would go on to become the world's largest semiconductor manufacturer and revolutionize computing with the invention of the microprocessor in 1971 (Intel 4004). Intel's founding marked the beginning of Silicon Valley's transformation into the global center of the technology industry."
                            }
                        }
                    }
                },
                {
                    1971, new YearData
                    {
                        Year = 1971,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel 4004",
                                Description = "The Intel 4004 was the world's first commercially available microprocessor, released on November 15, 1971. Designed by Federico Faggin, Ted Hoff, and Stanley Mazor at Intel, it was originally commissioned by Japanese calculator company Busicom. The 4004 was a complete CPU on a single chip, containing 2,300 transistors manufactured using 10-micrometer process technology. Despite being designed for calculators, the 4004's programmable nature made it revolutionary - it could be used for various applications. This single chip replaced what previously required multiple circuit boards. The Intel 4004 launched the microprocessor revolution, leading to the development of personal computers and transforming the electronics industry. It marked the beginning of the fourth generation of computers and enabled the computing power that would eventually reach homes and businesses worldwide.",
                                WordSize = 4,
                                ClockSpeed = 740,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 0,
                                OperationsPerSecond = 92000,
                                YearIntroduced = 1971,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1972, new YearData
                    {
                        Year = 1972,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel 8008",
                                Description = "The Intel 8008 was an 8-bit microprocessor released in April 1972, making it Intel's first 8-bit processor. Designed by Federico Faggin, it was originally commissioned by Computer Terminal Corporation (Datapoint) for their intelligent terminal. The 8008 contained 3,500 transistors and could address 16 KB of memory. While twice as powerful as the 4004, it had limitations in its architecture that would be addressed in its successor, the 8080. The 8008 was used in early personal computer kits and terminals, and it established the x86 instruction set foundation that would dominate personal computing for decades. The transition from 4-bit to 8-bit architecture was a crucial step in making microprocessors suitable for general-purpose computing applications.",
                                WordSize = 8,
                                ClockSpeed = 800,
                                ClockSpeedUnit = "KHz",
                                MemorySize = 0,
                                OperationsPerSecond = 300000,
                                YearIntroduced = 1972,
                                NumberSystem = NumberSystem.Binary
                            },
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Magnavox Odyssey - first generation of consoles",
                                Description = "The Magnavox Odyssey was the first commercial home video game console, designed by Ralph H. Baer and released in 1972. It used analog circuitry and had no sound, no color graphics, and no scoring system. Players used plastic overlays on the TV screen to create game environments. Despite its limitations, the Odyssey proved the viability of home gaming and sold approximately 350,000 units. It launched with 12 games and established the foundation for the home video game industry.",
                                Manufacturer = "Magnavox",
                                YearReleased = 1972,
                                Generation = 1,
                                ProcessorBits = 0,
                                ProcessorSpeed = 0,
                                ProcessorSpeedUnit = "MHz",
                                RAM = 0,
                                RAMUnit = "KB",
                                Graphics = "Analog, monochrome dots",
                                MaxColors = 1,
                                Resolution = "N/A",
                                StorageMedia = "Cartridge cards",
                                Price = 99.95m,
                                UnitsSold = 350,
                                NotableGames = new[] { "Table Tennis", "Skiing", "Haunted House" }
                            }
                        }
                    }
                },
                {
                    1973, new YearData
                    {
                        Year = 1973,
                        Item = new List<FactItem>
                        {
                            new FactItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "First CGI in Feature Film - Westworld",
                                Description = "In 1973, the science fiction film 'Westworld', directed by Michael Crichton, became the first feature film to use digital image processing to create computer-generated imagery (CGI). The film used 2D computer graphics to pixelate photography, creating the effect of the android gunslinger's point of view. The CGI sequences were created by John Whitney Jr. and his team, who developed software to digitize film frames and apply pixelation effects. Each frame took approximately 8 hours to process. While primitive by today's standards (only about 2.5 minutes of CGI in the entire film), this groundbreaking work demonstrated the potential of computer graphics in cinema. This pioneering achievement led to major milestones in CGI evolution: 'Tron' (1982) featured extensive computer graphics and virtual environments; 'Jaws 3-D' (1983) used early CGI for underwater scenes and creature effects; 'Young Sherlock Holmes' (1985) introduced the first fully CGI character - a stained-glass knight that could move and interact naturally with live actors, created by Pixar's John Lasseter; 'Terminator 2: Judgment Day' (1991) showcased groundbreaking liquid metal T-1000 character with morphing effects by Industrial Light & Magic, demonstrating advanced character transformation and fluid CGI animation; and 'Jurassic Park' (1993) revolutionized the industry with photorealistic CGI dinosaurs created by Industrial Light & Magic, proving that CGI could create believable living creatures. These advances transformed cinema, making CGI an essential tool in modern filmmaking."
                            }
                        }
                    }
                },
                {
                    1974, new YearData
                    {
                        Year = 1974,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel 8080",
                                Description = "The Intel 8080 was an 8-bit microprocessor released in April 1974, designed by Federico Faggin and Masatoshi Shima. It was a major improvement over the 8008, featuring a faster clock speed, more registers, and the ability to address 64 KB of memory. The 8080 contained 6,000 transistors and could execute approximately 290,000 instructions per second. It became one of the most influential microprocessors in history, powering the Altair 8800 (1975), which sparked the personal computer revolution. The 8080 was widely used in early personal computers, embedded systems, and industrial applications. Its instruction set became the foundation for the x86 architecture through its successors (8086/8088), which still influences modern processors today. The 8080's success established Intel as the leader in microprocessor technology.",
                                WordSize = 8,
                                ClockSpeed = 2,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 0,
                                OperationsPerSecond = 290000,
                                YearIntroduced = 1974,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1975, new YearData
                    {
                        Year = 1975,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "IBM 801",
                                Description = "The IBM 801 was an experimental 32-bit RISC (Reduced Instruction Set Computer) processor developed between 1975-1980 at IBM's Thomas J. Watson Research Center in Yorktown Heights, New York, under the leadership of John Cocke. It was one of the first RISC processors ever designed and became highly influential in computer architecture. The 801 project emphasized a load-store architecture, simple instruction formats, hardwired control (no microcode), and compiler optimization. It featured 32 general-purpose registers and executed most instructions in a single cycle at 66 MHz (in later implementations). While never released as a commercial product, the 801's architecture principles influenced numerous subsequent designs including IBM's POWER architecture (used in RS/6000), SPARC, MIPS, and ARM. The 801 demonstrated that simpler, streamlined instruction sets could achieve higher performance than complex CISC processors, fundamentally changing processor design philosophy. John Cocke received the 1987 Turing Award partly for his pioneering work on RISC architecture with the 801 project.",
                                WordSize = 32,
                                ClockSpeed = 66,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 0,
                                OperationsPerSecond = 66000000,
                                YearIntroduced = 1975,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1977, new YearData
                    {
                        Year = 1977,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Atari 2600 - second generation of consoles",
                                Description = "The Atari 2600 (originally Atari VCS) revolutionized home gaming and became one of the most iconic consoles of all time. Released in 1977, it popularized the use of ROM cartridges for game distribution, allowing players to build game libraries. Featuring the MOS 6507 processor and innovative TIA chip for graphics and sound, it could display 128 colors. The Atari 2600 dominated the late 1970s and early 1980s, selling over 30 million units. It featured legendary games like Pac-Man, Space Invaders, and Pitfall!. The console's success established Atari as a household name and helped create the modern video game industry, though it also played a central role in the 1983 video game crash.",
                                Manufacturer = "Atari",
                                YearReleased = 1977,
                                Generation = 2,
                                ProcessorBits = 8,
                                ProcessorSpeed = 1.19,
                                ProcessorSpeedUnit = "MHz",
                                RAM = 128,
                                RAMUnit = "bytes",
                                Graphics = "TIA chip, 128 colors",
                                MaxColors = 128,
                                Resolution = "160x192",
                                StorageMedia = "ROM Cartridge",
                                Price = 199m,
                                UnitsSold = 30000,
                                NotableGames = new[] { "Pac-Man", "Space Invaders", "Pitfall!", "Combat", "Adventure" }
                            }
                        }
                    }
                },
                {
                    1978, new YearData
                    {
                        Year = 1978,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel 8086",
                                Description = "The Intel 8086 was a 16-bit microprocessor released in June 1978, designed by Stephen Morse and a team at Intel. It featured 29,000 transistors and introduced the x86 architecture that would become the dominant processor architecture for personal computers for decades to come. The 8086 could address 1 MB of memory using a segmented memory model and featured a 16-bit internal and external data bus. While the 8086 itself was not widely adopted initially due to its cost, its 8-bit bus variant, the 8088, was chosen by IBM for the original IBM PC in 1981, ensuring the x86 architecture's dominance. The 8086 family was backward compatible with 8080 software, easing the transition for developers. The x86 architecture established by the 8086 evolved through generations (80186, 80286, 80386, 80486, Pentium) and continues in modern Intel and AMD processors, making it one of the most successful and long-lasting computer architectures in history.",
                                WordSize = 16,
                                ClockSpeed = 5,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 0,
                                OperationsPerSecond = 750000,
                                YearIntroduced = 1978,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1982, new YearData
                    {
                        Year = 1982,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Sinclair ZX Spectrum - 8 bits computer",
                                Description = "The Sinclair ZX Spectrum was a British home computer released in April 1982 by Sinclair Research. Designed by Sir Clive Sinclair, it became one of the most influential computers in Europe, particularly in the UK. The ZX Spectrum featured a Zilog Z80A processor running at 3.5 MHz and came in 16KB and 48KB RAM versions. Its distinctive rubber keyboard and colorful graphics (8 colors with attribute clash) made it instantly recognizable. The Spectrum was incredibly affordable (£125-£175) and spawned a massive software industry in the UK, with games loaded from cassette tapes. It sold over 5 million units and launched the careers of many game developers. The ZX Spectrum established a vibrant bedroom coding culture and played a crucial role in the British computer game industry. Classic games included Jet Set Willy, Manic Miner, and Elite.",
                                WordSize = 8,
                                ClockSpeed = 3.5,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 48,
                                OperationsPerSecond = 3500000,
                                YearIntroduced = 1982,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1983, new YearData
                    {
                        Year = 1983,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Nintendo Entertainment System (NES) - third generation of consoles",
                                Description = "The Nintendo Entertainment System (Famicom in Japan, 1983) revitalized the video game industry after the 1983 crash and became one of the most influential consoles ever made. Released in North America in 1985, the NES featured the Ricoh 2A03 processor and brought arcade-quality gaming to homes. Nintendo implemented strict quality control and introduced the Nintendo Seal of Quality. The NES sold over 61 million units worldwide and established Nintendo as a gaming giant. It introduced legendary franchises like Super Mario Bros., The Legend of Zelda, and Metroid. The console's success proved that the home gaming market was viable and set standards for the industry that persist today.",
                                Manufacturer = "Nintendo",
                                YearReleased = 1983,
                                Generation = 3,
                                ProcessorBits = 8,
                                ProcessorSpeed = 1.79,
                                ProcessorSpeedUnit = "MHz",
                                RAM = 2,
                                RAMUnit = "KB",
                                Graphics = "Picture Processing Unit (PPU), 52 colors",
                                MaxColors = 52,
                                Resolution = "256x240",
                                StorageMedia = "ROM Cartridge",
                                Price = 199m,
                                UnitsSold = 61910,
                                NotableGames = new[] { "Super Mario Bros.", "The Legend of Zelda", "Metroid", "Mega Man", "Castlevania" }
                            }
                        }
                    }
                },
                {
                    1985, new YearData
                    {
                        Year = 1985,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel 80386",
                                Description = "The Intel 80386 (i386) was a 32-bit microprocessor released in October 1985, representing a revolutionary advancement in PC computing. Designed by John Crawford and Don Alpert, it contained 275,000 transistors and was the first fully 32-bit processor in the x86 family. The 80386 could address 4 GB of physical memory and up to 64 TB of virtual memory using its advanced memory management unit with paging support. It introduced protected mode with hardware-based memory protection and multitasking capabilities, enabling modern operating systems like Windows NT and Linux to run efficiently. The 80386 was fully backward compatible with 8086 and 80286 software while adding powerful new 32-bit instructions. It became the foundation for the modern PC, with variants remaining in production for over 20 years. The 80386 enabled the transition from DOS-based computing to modern multitasking operating systems and established 32-bit computing as the standard for personal computers throughout the 1990s and 2000s.",
                                WordSize = 32,
                                ClockSpeed = 16,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 0,
                                OperationsPerSecond = 11000000,
                                YearIntroduced = 1985,
                                NumberSystem = NumberSystem.Binary
                            },
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Commodore Amiga 1000 - 16 bits computer",
                                Description = "The Commodore Amiga 1000 was released in July 1985 and became one of the most advanced and beloved home computers of its era. Designed by a team including Jay Miner, it featured the Motorola 68000 processor and custom chips (Agnus, Denise, Paula) that provided revolutionary multimedia capabilities. The Amiga pioneered preemptive multitasking with AmigaOS, displayed up to 4,096 colors, and featured 4-channel stereo sound. It excelled at graphics, video production, and gaming, making it hugely popular in Europe. The Amiga was widely used in television production, video editing (with Video Toaster), and 3D rendering. It hosted legendary games like Lemmings, Sensible Soccer, and Shadow of the Beast. The Amiga's architecture was ahead of its time, influencing modern computing concepts. Despite Commodore's bankruptcy in 1994, the Amiga developed a devoted following and is still celebrated today for its technical innovation and cultural impact.",
                                WordSize = 16,
                                ClockSpeed = 7.16,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 256,
                                OperationsPerSecond = 7160000,
                                YearIntroduced = 1985,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1989, new YearData
                    {
                        Year = 1989,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel 80486",
                                Description = "The Intel 80486 (i486 or 486) was a 32-bit microprocessor released in April 1989, representing a major performance leap over the 80386. It contained 1.2 million transistors and integrated features that were previously separate chips: an 8 KB L1 cache, a floating-point unit (FPU), and enhanced bus interface. The 486 used instruction pipelining to execute multiple instructions simultaneously, dramatically improving performance. Running at speeds from 25 MHz to 100 MHz (in later DX4 versions), the 486 delivered roughly twice the performance per clock cycle compared to the 386. The integration of the FPU made it particularly strong for mathematical and graphics applications. The 486 became the standard processor for PCs in the early 1990s and was widely used for running Windows 3.1 and early versions of Windows 95. It powered the explosion of multimedia computing and gaming in the 1990s. The 486 architecture remained in production until 2007, making it one of the longest-lived x86 processor designs.",
                                WordSize = 32,
                                ClockSpeed = 25,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 0,
                                OperationsPerSecond = 54000000,
                                YearIntroduced = 1989,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1990, new YearData
                    {
                        Year = 1990,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "IBM RS/6000",
                                Description = "The IBM RS/6000 (RISC System/6000) was a family of RISC-based Unix workstations and servers introduced by IBM in February 1990. It was based on IBM's POWER (Performance Optimization With Enhanced RISC) architecture, which used a superscalar design with multiple execution units. The RS/6000 ran IBM's AIX operating system (a Unix variant) and was designed for high-performance technical computing, scientific applications, and commercial database workloads. The initial models featured 32-bit processors running at 20-30 MHz with performance ranging from 27 to 42 MIPS. The RS/6000 line was notable for its scalability, with systems ranging from desktop workstations to large symmetric multiprocessing (SMP) servers. It competed with workstations from Sun Microsystems, HP, and DEC in the technical computing market. The POWER architecture developed for RS/6000 evolved into PowerPC (through Apple-IBM-Motorola alliance) and continued through IBM's POWER series, which remains one of the leading high-performance processor architectures today, particularly in supercomputing and enterprise servers.",
                                WordSize = 32,
                                ClockSpeed = 25,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 8192,
                                OperationsPerSecond = 35000000,
                                YearIntroduced = 1990,
                                NumberSystem = NumberSystem.Binary
                            },
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Super Nintendo Entertainment System (SNES) - 4th generation of consoles",
                                Description = "The Super Nintendo Entertainment System (Super Famicom in Japan) was Nintendo's 16-bit console released in 1990 in Japan and 1991 in North America. It featured the Ricoh 5A22 processor and advanced graphics capabilities including Mode 7 for pseudo-3D effects. The SNES competed directly with Sega Genesis and won through superior graphics, sound (using Sony's S-SMP sound chip), and an incredible game library. It sold over 49 million units worldwide and hosted some of gaming's most beloved titles including Super Mario World, The Legend of Zelda: A Link to the Past, Super Metroid, and Final Fantasy VI. The SNES represented the pinnacle of 2D gaming and established Nintendo's reputation for quality first-party games.",
                                Manufacturer = "Nintendo",
                                YearReleased = 1990,
                                Generation = 4,
                                ProcessorBits = 16,
                                ProcessorSpeed = 3.58,
                                ProcessorSpeedUnit = "MHz",
                                RAM = 128,
                                RAMUnit = "KB",
                                Graphics = "PPU with Mode 7, 32,768 colors",
                                MaxColors = 32768,
                                Resolution = "256x224 to 512x448",
                                StorageMedia = "ROM Cartridge",
                                Price = 199m,
                                UnitsSold = 49100,
                                NotableGames = new[] { "Super Mario World", "The Legend of Zelda: A Link to the Past", "Super Metroid", "Chrono Trigger", "Final Fantasy VI" }
                            }
                        }
                    }
                },
                {
                    1993, new YearData
                    {
                        Year = 1993,
                        Item = new List<FactItem>
                        {
                            new ComputerItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Intel Pentium",
                                Description = "The Intel Pentium (P5 microarchitecture) was released on March 22, 1993, marking a major shift in Intel's branding strategy from numbered processors (80586) to trademarked names. The original Pentium contained 3.1 million transistors and introduced superscalar architecture with two instruction pipelines, allowing it to execute two instructions per clock cycle. It featured separate 8 KB caches for data and instructions, improved branch prediction, and a 64-bit data bus (while maintaining 32-bit internal architecture). Running initially at 60-66 MHz and later reaching 200 MHz, the Pentium delivered dramatically better performance than the 486. The Pentium became synonymous with high-performance computing in the mid-1990s and the 'Intel Inside' marketing campaign made it a household name. It powered the Windows 95 era and the explosive growth of internet computing. The Pentium also survived the famous FDIV bug discovered in 1994, which became one of the first major CPU bugs to receive widespread public attention. The Pentium brand proved so successful that Intel continued using it for multiple generations of processors.",
                                WordSize = 32,
                                ClockSpeed = 60,
                                ClockSpeedUnit = "MHz",
                                MemorySize = 0,
                                OperationsPerSecond = 188000000,
                                YearIntroduced = 1993,
                                NumberSystem = NumberSystem.Binary
                            }
                        }
                    }
                },
                {
                    1994, new YearData
                    {
                        Year = 1994,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Sony PlayStation - 5th generation of consoles",
                                Description = "The Sony PlayStation revolutionized gaming when it launched in December 1994 in Japan (1995 in North America). As Sony's first foray into gaming, it featured a 32-bit MIPS R3000A processor and was the first console to ship over 100 million units. The PlayStation popularized CD-ROM gaming, offering larger games with FMV cutscenes and CD-quality audio. It attracted mature audiences with titles like Resident Evil, Metal Gear Solid, and Final Fantasy VII. The PlayStation's 3D graphics capabilities, developer-friendly architecture, and aggressive marketing positioned it as the industry leader, defeating Nintendo 64 and Sega Saturn. It established Sony as a gaming giant and proved that CD-based media was the future of gaming.",
                                Manufacturer = "Sony",
                                YearReleased = 1994,
                                Generation = 5,
                                ProcessorBits = 32,
                                ProcessorSpeed = 33.87,
                                ProcessorSpeedUnit = "MHz",
                                RAM = 2,
                                RAMUnit = "MB",
                                Graphics = "GPU, 16.7 million colors",
                                MaxColors = 16777216,
                                Resolution = "256x224 to 640x480",
                                StorageMedia = "CD-ROM",
                                Price = 299m,
                                UnitsSold = 102490,
                                NotableGames = new[] { "Final Fantasy VII", "Metal Gear Solid", "Resident Evil", "Crash Bandicoot", "Gran Turismo" }
                            }
                        }
                    }
                },
                {
                    2000, new YearData
                    {
                        Year = 2000,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Sony PlayStation 2 - 6th generation of consoles",
                                Description = "The PlayStation 2, released in March 2000, became the best-selling console of all time with over 155 million units sold. It featured the powerful Emotion Engine processor and introduced DVD playback, making it an affordable DVD player as well as a gaming console. The PS2's massive game library of over 3,800 titles, backward compatibility with PS1 games, and dominance in Japan, North America, and Europe made it a cultural phenomenon. It hosted legendary exclusives like God of War, Shadow of the Colossus, and Grand Theft Auto: San Andreas. The PS2 remained in production until 2013, making it one of the longest-lived consoles ever. It defined the 6th generation and cemented Sony's dominance in console gaming.",
                                Manufacturer = "Sony",
                                YearReleased = 2000,
                                Generation = 6,
                                ProcessorBits = 64,
                                ProcessorSpeed = 294.912,
                                ProcessorSpeedUnit = "MHz",
                                RAM = 32,
                                RAMUnit = "MB",
                                Graphics = "Graphics Synthesizer, 16.7 million colors",
                                MaxColors = 16777216,
                                Resolution = "256x224 to 1920x1080",
                                StorageMedia = "DVD-ROM",
                                Price = 299m,
                                UnitsSold = 155000,
                                NotableGames = new[] { "Grand Theft Auto: San Andreas", "God of War", "Shadow of the Colossus", "Final Fantasy X", "Metal Gear Solid 3" }
                            }
                        }
                    }
                },
                {
                    2005, new YearData
                    {
                        Year = 2005,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Xbox 360 - 7th generation of consoles",
                                Description = "Microsoft's Xbox 360, launched in November 2005, defined the 7th console generation with HD gaming, robust online services via Xbox Live, and multimedia capabilities. Featuring a custom tri-core PowerPC processor and ATI Xenos GPU, it delivered stunning graphics and performance. The Xbox 360 popularized digital distribution, achievements, and online multiplayer gaming. It sold over 84 million units and hosted major exclusives like Halo 3, Gears of War, and Forza. Despite the infamous Red Ring of Death hardware failures, the Xbox 360 competed strongly with PS3 and Wii, establishing Microsoft as a major gaming platform holder. It bridged the gap between console and PC gaming and set standards for online gaming that persist today.",
                                Manufacturer = "Microsoft",
                                YearReleased = 2005,
                                Generation = 7,
                                ProcessorBits = 64,
                                ProcessorSpeed = 3.2,
                                ProcessorSpeedUnit = "GHz",
                                RAM = 512,
                                RAMUnit = "MB",
                                Graphics = "ATI Xenos GPU, 500 MHz",
                                MaxColors = 16777216,
                                Resolution = "Up to 1920x1080",
                                StorageMedia = "DVD-ROM, HDD",
                                Price = 399m,
                                UnitsSold = 84000,
                                NotableGames = new[] { "Halo 3", "Gears of War", "Forza Motorsport", "The Elder Scrolls V: Skyrim", "Red Dead Redemption" }
                            }
                        }
                    }
                },
                {
                    2006, new YearData
                    {
                        Year = 2006,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Sony PlayStation 3 - 7th generation of consoles",
                                Description = "The Sony PlayStation 3 launched in November 2006 as a technologically ambitious console featuring the powerful Cell Broadband Engine processor co-developed by Sony, Toshiba, and IBM. It was the first console with a Blu-ray player, helping Sony win the HD format war against HD-DVD. The PS3 featured sophisticated graphics with the NVIDIA RSX 'Reality Synthesizer', built-in Wi-Fi, and free online gaming through PlayStation Network. Despite a high launch price ($499-$599) and initial struggles, the PS3 eventually sold over 87 million units. It hosted acclaimed exclusives like The Last of Us, Uncharted series, God of War III, and LittleBigPlanet. The Cell processor's complex architecture was challenging for developers but enabled impressive first-party titles. The PS3 also served as a media center and supported Linux installation early on. It successfully competed with Xbox 360 and helped establish Blu-ray as the dominant physical media format.",
                                Manufacturer = "Sony",
                                YearReleased = 2006,
                                Generation = 7,
                                ProcessorBits = 64,
                                ProcessorSpeed = 3.2,
                                ProcessorSpeedUnit = "GHz",
                                RAM = 256,
                                RAMUnit = "MB",
                                Graphics = "NVIDIA RSX 'Reality Synthesizer', 550 MHz",
                                MaxColors = 16777216,
                                Resolution = "Up to 1920x1080",
                                StorageMedia = "Blu-ray, HDD",
                                Price = 599m,
                                UnitsSold = 87400,
                                NotableGames = new[] { "The Last of Us", "Uncharted 2: Among Thieves", "God of War III", "LittleBigPlanet", "Metal Gear Solid 4" }
                            }
                        }
                    }
                },
                {
                    2013, new YearData
                    {
                        Year = 2013,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Sony PlayStation 4 - 8th generation of consoles",
                                Description = "The PlayStation 4, launched in November 2013, became one of the most successful consoles ever with over 117 million units sold. It featured an AMD Jaguar x86-64 processor and Radeon GPU, delivering true 1080p gaming and eventually 4K support with PS4 Pro. The PS4's focus on gaming (vs. Xbox One's multimedia approach) resonated with players. It dominated the 8th generation with exclusives like The Last of Us Part II, God of War (2018), Spider-Man, Bloodborne, and Horizon Zero Dawn. The PS4 introduced social features like Share button for streaming and screenshots, PlayStation VR support, and a thriving indie game scene. Its success re-established Sony's position as the market leader in console gaming.",
                                Manufacturer = "Sony",
                                YearReleased = 2013,
                                Generation = 8,
                                ProcessorBits = 64,
                                ProcessorSpeed = 1.6,
                                ProcessorSpeedUnit = "GHz",
                                RAM = 8,
                                RAMUnit = "GB",
                                Graphics = "AMD Radeon, 1.84 TFLOPS",
                                MaxColors = 16777216,
                                Resolution = "Up to 3840x2160",
                                StorageMedia = "Blu-ray, HDD/SSD",
                                Price = 399m,
                                UnitsSold = 117000,
                                NotableGames = new[] { "The Last of Us Part II", "God of War", "Spider-Man", "Bloodborne", "Horizon Zero Dawn" }
                            }
                        }
                    }
                },
                {
                    2020, new YearData
                    {
                        Year = 2020,
                        Item = new List<FactItem>
                        {
                            new ConsoleItem
                            {
                                Id = Guid.NewGuid(),
                                Name = "Sony PlayStation 5 - 9th generation of consoles",
                                Description = "The PlayStation 5, released in November 2020, ushered in the 9th generation of consoles with groundbreaking features. Powered by a custom AMD Zen 2 CPU and RDNA 2 GPU, it delivers true 4K/60fps gaming with ray tracing and up to 120fps support. The revolutionary ultra-high-speed SSD eliminates load times and enables new game design possibilities. The DualSense controller's haptic feedback and adaptive triggers provide immersive tactile experiences. The PS5 features backward compatibility with PS4 games, 3D audio via Tempest Engine, and support for 8K output. Despite supply shortages at launch, the PS5 has sold over 50 million units (as of 2024) with stunning exclusives like Demon's Souls Remake, Ratchet & Clank: Rift Apart, and Returnal, representing the cutting edge of console gaming technology.",
                                Manufacturer = "Sony",
                                YearReleased = 2020,
                                Generation = 9,
                                ProcessorBits = 64,
                                ProcessorSpeed = 3.5,
                                ProcessorSpeedUnit = "GHz",
                                RAM = 16,
                                RAMUnit = "GB",
                                Graphics = "AMD RDNA 2, 10.28 TFLOPS",
                                MaxColors = 16777216,
                                Resolution = "Up to 7680x4320 (8K)",
                                StorageMedia = "Ultra HD Blu-ray, SSD",
                                Price = 499m,
                                UnitsSold = 50000,
                                NotableGames = new[] { "Demon's Souls", "Ratchet & Clank: Rift Apart", "Returnal", "Horizon Forbidden West", "Spider-Man: Miles Morales" }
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
                kvp => kvp.Value.Item.OfType<ComputerItem>().ToList()
            );
        }
    }
}
