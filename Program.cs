using System;
using System.Threading;
using WinApi;

// 11. Створити три процеси. Якщо через 5 секунд усі процеси активні,
// тоді перший процес завершити через 5 секунд, усі інші через 10 секунд
// після завершення першого. Інакше через 3 секунди завершити усі активні.
// Використати можливості OS.

internal class Program
{
    static void Main(string[] args)
    {
        var p1 = WinApiFuncs.CreateProcess("ConsoleTest.exe a1 a2 a3", WinApiFuncs.CREATE_NEW_CONSOLE);

        var p2 = WinApiFuncs.CreateProcess("ConsoleTest.exe b1", WinApiFuncs.CREATE_NEW_CONSOLE);

        var p3 = WinApiFuncs.CreateProcess("ConsoleTest.exe c1 c2", WinApiFuncs.CREATE_NEW_CONSOLE);

        Console.WriteLine("Процеси запущено");

        WinApiFuncs.CloseHandle(p1.hThread);
        WinApiFuncs.CloseHandle(p2.hThread);
        WinApiFuncs.CloseHandle(p3.hThread);

        IntPtr[] handles = new IntPtr[3];
        handles[0] = p1.hProcess;
        handles[1] = p2.hProcess;
        handles[2] = p3.hProcess;

        Console.WriteLine("Очікуємо 5 секунд для перевірки стану процесів...");
        Thread.Sleep(5000);

        bool active1 = IsActive(p1.hProcess);
        bool active2 = IsActive(p2.hProcess);
        bool active3 = IsActive(p3.hProcess);

        if (active1 && active2 && active3)
        {
            Console.WriteLine("Через 5 секунд усі процеси активні.");

            Console.WriteLine("Очікуємо ще 5 секунд...");
            Thread.Sleep(5000);

            TerminateIfActive(p1.hProcess, "перший");

            Console.WriteLine("Очікуємо 10 секунд після завершення першого процесу...");
            Thread.Sleep(10000);

            TerminateIfActive(p2.hProcess, "другий");
            TerminateIfActive(p3.hProcess, "третій");
        }
        else
        {
            Console.WriteLine("Через 5 секунд не всі процеси активні.");

            Console.WriteLine("Очікуємо 3 секунди...");
            Thread.Sleep(3000);

            for (int i = 0; i < handles.Length; i++)
            {
                TerminateIfActive(handles[i], $"{i + 1}-й");
            }
        }

        foreach (var h in handles)
            WinApiFuncs.CloseHandle(h);

        Console.WriteLine("Роботу програми завершено.");
        Console.ReadLine();
    }

    static bool IsActive(IntPtr handle)
    {
        return WinApiFuncs.WaitForSingleObject(handle, 0) == WinApiFuncs.WAIT_TIMEOUT;
    }

    static void TerminateIfActive(IntPtr handle, string name)
    {
        if (IsActive(handle))
        {
            Console.WriteLine($"Завершуємо {name} процес.");
            WinApiFuncs.TerminateProcess(handle, 0);
        }
        else
        {
            Console.WriteLine($"{name} процес вже був завершений.");
        }
    }
}