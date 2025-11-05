using System;
using System.Text;

namespace Lab3_4_Variant12
{
    
    public class PoolEventArgs : EventArgs
    {
        public double CurrentLevel { get; }
        public double MaxLevel { get; }
        public double OverflowAmount => CurrentLevel - MaxLevel;

        public PoolEventArgs(double currentLevel, double maxLevel)
        {
            CurrentLevel = currentLevel;
            MaxLevel = maxLevel;
        }
    }

    
    public class Pool
    {
        public double MaxVolume { get; }            
        public double CurrentVolume { get; private set; }  

        
        public event EventHandler<PoolEventArgs>? Overflow;

        public Pool(double maxVolume)
        {
            MaxVolume = maxVolume;
            CurrentVolume = 0;
        }

        
        public void AddWater(double amount)
        {
            CurrentVolume += amount;
            Console.WriteLine($" Додано {amount} л. Рівень води: {CurrentVolume} л.");

            if (CurrentVolume > MaxVolume)
                Overflow?.Invoke(this, new PoolEventArgs(CurrentVolume, MaxVolume));
        }

        
        public void Drain(double amount)
        {
            CurrentVolume = Math.Max(CurrentVolume - amount, 0);
            Console.WriteLine($"⬇️ Злито {amount} л. Рівень води: {CurrentVolume} л.");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;

            Console.WriteLine("модель басейну SuperMegaUselessPool\n");

           
            var pool = new Pool(1000);
            pool.Overflow += OnPoolOverflow; 

            
            Func<string, (int digits, int letters, int others)> analyze = text =>
            {
                int digits = 0, letters = 0, others = 0;
                foreach (char c in text)
                {
                    if (char.IsDigit(c)) digits++;
                    else if (char.IsLetter(c)) letters++;
                    else others++;
                }
                return (digits, letters, others);
            };

            
            while (true)
            {
                Console.WriteLine("\nВведіть рядок (або 'exit' для виходу):");
                string input = Console.ReadLine() ?? "";

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                
                var result = analyze(input);

                Console.WriteLine($"\nРезультати аналізу:");
                Console.WriteLine($"Літер: {result.letters}, Цифр: {result.digits}, Інших символів: {result.others}");

                
                double addedWater = result.letters * 10 + result.digits * 25 + result.others * 5;

                Console.WriteLine($"➡️ Додаємо у басейн {addedWater} літрів води...");
                pool.AddWater(addedWater);

                Console.WriteLine("\nБажаєте злити воду? (так/ні)");
                string? answer = Console.ReadLine();
                if (answer?.ToLower() == "так")
                {
                    Console.WriteLine("Скільки літрів злити?");
                    if (double.TryParse(Console.ReadLine(), out double drain))
                        pool.Drain(drain);
                }
            }

            Console.WriteLine("\nПрограма завершена. Дякуємо!");
        }

        
        static void OnPoolOverflow(object? sender, PoolEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n УВАГА! Басейн переповнено!");
            Console.WriteLine($"Поточний рівень: {e.CurrentLevel:F1} л, Максимальний: {e.MaxLevel:F1} л.");
            Console.WriteLine($"Перелив: {e.OverflowAmount:F1} л.");
            Console.ResetColor();
        }
    }
}
