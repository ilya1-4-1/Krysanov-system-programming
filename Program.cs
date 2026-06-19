using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int size = 100000;
        int[] array = new int[size];
        Random rnd = new Random();
        for (int i = 0; i < size; i++) array[i] = rnd.Next(1, 100);

        
        Stopwatch sw1 = Stopwatch.StartNew();  // Запускаем секундомер ДО цикла
        long sum1 = 0;
        for (int i = 0; i < array.Length; i++) sum1 += array[i];
        sw1.Stop();  // Останавливаем ПОСЛЕ цикла

        
        Stopwatch sw2 = Stopwatch.StartNew();  // Запускаем секундомер ДО цикла
        long sum2 = 0;
        object locker = new object();
        Parallel.For(0, array.Length, i =>
        {
            lock (locker) sum2 += array[i];
        });
        sw2.Stop();  

        Console.WriteLine($"Обычный цикл: сумма={sum1}, время={sw1.ElapsedMilliseconds} мс");
        Console.WriteLine($"Parallel.For: сумма={sum2}, время={sw2.ElapsedMilliseconds} мс");
        Console.WriteLine($"Ускорение: {sw1.ElapsedMilliseconds - sw2.ElapsedMilliseconds} мс");
    }
}
