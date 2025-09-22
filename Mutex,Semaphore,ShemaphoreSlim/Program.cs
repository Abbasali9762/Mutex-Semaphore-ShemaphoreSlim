using System;
using System.Threading;

//class MutexExample
//{
//    private static Mutex mutex = new Mutex();
//    private static int counter = 0;

//    public static void Main()
//    {
//        for (int i = 0; i < 5; i++)
//        {
//            Thread thread = new Thread(IncrementCounter);
//            thread.Name = $"Thread {i + 1}";
//            thread.Start();
//        }

//        Thread.Sleep(2000);
//        Console.WriteLine($"Final counter value: {counter}");
//    }

//    static void IncrementCounter()
//    {
//        Console.WriteLine($"{Thread.CurrentThread.Name} mutexi gözləyir...");

//        mutex.WaitOne(); 

//        try
//        {
//            Console.WriteLine($"{Thread.CurrentThread.Name} mutexi aldı");

            
//            int temp = counter;
//            Thread.Sleep(100);
//            counter = temp + 1;

//            Console.WriteLine($"{Thread.CurrentThread.Name} counteri artırdı: {counter}");
//        }
//        finally
//        {
//            mutex.ReleaseMutex();
//            Console.WriteLine($"{Thread.CurrentThread.Name} mutexi buraxdı");
//        }
//    }
//}


//class SemaphoreExample
//{
//    private static Semaphore semaphore = new Semaphore(2, 2);
//    private static int sharedResource = 0;

//    public static void Main()
//    {
//        for (int i = 0; i < 5; i++)
//        {
//            Thread thread = new Thread(AccessResource);
//            thread.Name = $"Thread {i + 1}";
//            thread.Start();
//        }

//        Thread.Sleep(3000);
//        Console.WriteLine($"Paylaşılan resursun son dəyəri: {sharedResource}");
//    }

//    static void AccessResource()
//    {
//        Console.WriteLine($"{Thread.CurrentThread.Name} semaforu gözləyir...");

//        semaphore.WaitOne();

//        try
//        {
//            Console.WriteLine($"{Thread.CurrentThread.Name} semaforu aldı. İcazə verilən thread sayı: {2 - semaphore.Release()}");

//            sharedResource++;
//            Console.WriteLine($"{Thread.CurrentThread.Name} resursu işlədir: {sharedResource}");
//            Thread.Sleep(1000);
//        }
//        finally
//        {
//            semaphore.Release();
//            Console.WriteLine($"{Thread.CurrentThread.Name} semaforu buraxdı");
//        }
//    }
//}

//class SemaphoreSlimExample
//{
//    private static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(3, 3);
//    private static int concurrentOperations = 0;
//    private static int maxConcurrent = 0;

//    public static async Task Main()
//    {
//        Task[] tasks = new Task[10];

//        for (int i = 0; i < 10; i++)
//        {
//            tasks[i] = ProcessDataAsync(i);
//        }

//        await Task.WhenAll(tasks);

//        Console.WriteLine($"Maksimum eyni vaxtda işləyən thread sayı: {maxConcurrent}");
//    }

//    static async Task ProcessDataAsync(int id)
//    {
//        Console.WriteLine($"Task {id} semaforu gözləyir...");

//        await semaphoreSlim.WaitAsync();

//        try
//        {
//            Interlocked.Increment(ref concurrentOperations);
//            UpdateMaxConcurrent();

//            Console.WriteLine($"Task {id} semaforu aldı. Hazırda işləyən: {concurrentOperations}");

//            await Task.Delay(2000);

//            Console.WriteLine($"Task {id} işini bitirdi");
//        }
//        finally
//        {
//            Interlocked.Decrement(ref concurrentOperations);
//            semaphoreSlim.Release();
//        }
//    }

//    static void UpdateMaxConcurrent()
//    {
//        int current = concurrentOperations;
//        int oldMax = maxConcurrent;

//        while (current > oldMax)
//        {
//            if (Interlocked.CompareExchange(ref maxConcurrent, current, oldMax) == oldMax)
//                break;

//            oldMax = maxConcurrent;
//        }
//    }
//}