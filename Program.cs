using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Task t1 = Task.Run(() => Console.WriteLine("Task 1"));
        Task t2 = Task.Run(() => Console.WriteLine("Task 2"));
        Task t3 = Task.Run(() => Console.WriteLine("Task 3"));

        await Task.WhenAll(t1, t2, t3);

        Task<long> factorialTask = Task.Run(() =>
        {
            long r = 1;
            for (int i = 1; i <= 5; i++)
                r *= i;
            return r;
        });

        Task<int> sumTask = Task.Run(() =>
        {
            int s = 0;
            for (int i = 1; i <= 100; i++)
                s += i;
            return s;
        });

        await Task.WhenAll(factorialTask, sumTask);

        Console.WriteLine(factorialTask.Result);
        Console.WriteLine(sumTask.Result);

        int[] a = { 1, 2, 3, 4, 5, 6 };

        Task<int> p1 = Task.Run(() =>
        {
            int s = 0;
            for (int i = 0; i < a.Length / 2; i++)
                s += a[i];
            return s;
        });

        Task<int> p2 = Task.Run(() =>
        {
            int s = 0;
            for (int i = a.Length / 2; i < a.Length; i++)
                s += a[i];
            return s;
        });

        await Task.WhenAll(p1, p2);

        Console.WriteLine(p1.Result + p2.Result);
    }
}