using System;
using System.Numerics;
using System.Threading;

class SumWorker
{
    private readonly int id;
    private readonly int step;
    private bool canStop = false;

    public BigInteger Sum { get; private set; } = 0;
    public long Count { get; private set; } = 0;

    public SumWorker(int id, int step)
    {
        this.id = id;
        this.step = step;
    }

    public void Stop()
    {
        canStop = true;
    }

    public void Run()
    {
        long current = 0;

        while (!canStop)
        {
            Sum += current;
            Count++;
            current += step;
        }

        Console.WriteLine($"Потік №{id}");
        Console.WriteLine($"Крок: {step}");
        Console.WriteLine($"Сума: {Sum}");
        Console.WriteLine($"Кількість доданків: {Count}");
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть кількість потоків: ");
        int threadCount = int.Parse(Console.ReadLine()!);

        Console.Write("Введіть час роботи кожного потоку в секундах: ");
        int seconds = int.Parse(Console.ReadLine()!);

        SumWorker[] workers = new SumWorker[threadCount];
        Thread[] threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            workers[i] = new SumWorker(i + 1, i + 1);
            threads[i] = new Thread(workers[i].Run);
            threads[i].Start();
        }

        Thread controller = new Thread(() =>
        {
            for (int i = 0; i < threadCount; i++)
            {
                Thread.Sleep(seconds * 1000);
                workers[i].Stop();
            }
        });

        controller.Start();

        for (int i = 0; i < threadCount; i++)
        {
            threads[i].Join();
        }

        controller.Join();

        Console.WriteLine("Усі потоки завершили роботу.");
    }
}