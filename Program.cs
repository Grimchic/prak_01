// Console.WriteLine($"Компьютер: {Environment.MachineName}");
// Console.WriteLine($"Пользователь: {Environment.UserName}");
// Console.WriteLine($"Дата и время: {DateTime.Now:dd.MM.yyyy HH:mm}");

// // Исследование 1
// Console.WriteLine($"ОС: {Environment.OSVersion}");
// Console.WriteLine($"64-битная ОС: {Environment.Is64BitOperatingSystem}");

// // Исследование 2
// Console.WriteLine($"Логических процессоров: {Environment.ProcessorCount}");

// // Исследование 3
// Console.WriteLine($"PID процесса: {Environment.ProcessId}");
// long memory = Environment.WorkingSet / 1024 / 1024;
// Console.WriteLine($"Память процесса: {memory} МБ");
// Console.ReadLine();

using System.Diagnostics; 
// задание 2:

Console.WriteLine("МИНИ-МОНИТОР СИСТЕМЫ\n");

Console.WriteLine($"Компьютер: {Environment.MachineName}");
Console.WriteLine($"Пользователь: {Environment.UserName}");
Console.WriteLine($"ОС: {Environment.OSVersion}");
Console.WriteLine($"64-битная ОС: {Environment.Is64BitOperatingSystem}");
Console.WriteLine($"Логических процессоров: {Environment.ProcessorCount}\n");

Process currentProcess = Process.GetCurrentProcess();
Console.WriteLine($"PID процесса: {currentProcess.Id}\n");
Console.WriteLine("Память процесса:");

for (int i = 1; i <= 3; i++)
{
    currentProcess.Refresh();
    long memory = currentProcess.WorkingSet64 / 1024 / 1024;
    Console.WriteLine($"{i} измерение: {memory} МБ");
    if (i < 3)
    {
        Console.WriteLine("Обновите окно через несколько секунд...");
        Console.ReadLine();
    }
}
Console.WriteLine("Исследование завершено.");
