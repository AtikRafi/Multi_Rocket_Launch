

using System;
using System.Threading;
using System.Threading.Tasks;

namespace MultiRocketParallelLaunch
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Clear();

            Console.WriteLine("=== 🚀 Multi-Rocket Parallel Launch Simulation ===\n");
            Console.WriteLine("Press ENTER to start countdown...");
            Console.ReadLine();

            
            await CountdownAsync(5);

            
            await Task.WhenAll(
                LaunchRocketAsync("Apollo", 10),
                LaunchRocketAsync("Falcon", 35),
                LaunchRocketAsync("Starship", 60)
            );

            Console.SetCursorPosition(0, Console.WindowHeight - 1);
            Console.WriteLine("\n✅ All rockets have reached orbit!");
            Console.CursorVisible = true;
        }

        static async Task CountdownAsync(int seconds)
        {
            for (int i = seconds; i >= 1; i--)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.WriteLine($"T-{i} seconds to launch...");
                await Task.Delay(1000);
            }

            Console.Clear();
            Console.WriteLine("🔥 Ignition sequence start!");
            await Task.Delay(1000);
            Console.Clear();
        }

        static async Task LaunchRocketAsync(string rocketName, int xPosition)
        {
            string[] rocket = new string[]
            {
                "   ^  ",
                "  / \\ ",
                "  | | ",
                " /___\\",
                " |   |",
                " |___|"
            };

            string[] flames = new string[]
            {
                "  | | ",
                "  \\ / ",
                "   v  "
            };

            Random rnd = new Random();
            int rocketHeight = rocket.Length + flames.Length;
            int bottomY = Console.WindowHeight - rocketHeight - 2;

            for (int offset = 0; offset <= bottomY + rocketHeight; offset++)
            {
                int topY = bottomY - offset;

                lock (Console.Out) 
                {
                    
                    for (int j = 0; j < rocketHeight + 1; j++)
                    {
                        int clearY = topY + j;
                        if (clearY >= 0 && clearY < Console.WindowHeight)
                        {
                            Console.SetCursorPosition(xPosition, clearY);
                            Console.Write(new string(' ', 10)); 
                        }
                    }

                    
                    for (int j = 0; j < rocket.Length; j++)
                    {
                        int drawY = topY + j;
                        if (drawY >= 0 && drawY < Console.WindowHeight)
                        {
                            Console.SetCursorPosition(xPosition, drawY);
                            Console.Write(rocket[j]);
                        }
                    }

                    
                    string flame = flames[offset % flames.Length];
                    int flameY = topY + rocket.Length;
                    if (flameY >= 0 && flameY < Console.WindowHeight)
                    {
                        Console.SetCursorPosition(xPosition, flameY);
                        Console.Write(flame);
                    }

                    
                    int labelY = Math.Max(0, topY - 1);
                    Console.SetCursorPosition(xPosition, labelY);
                    Console.Write($"[{rocketName}]");
                }

                await Task.Delay(100 + rnd.Next(30, 80));
            }

            
            lock (Console.Out)
            {
                Console.SetCursorPosition(xPosition, 1);
                Console.Write($"[{rocketName}] 🚀 Orbit!");
            }
        }
    }
}



