using System.Collections.Generic;
using System.IO;
using System.Text;

string missingPath = Path.Combine("data", "missing-example.txt");

try
{
    string missingText = File.ReadAllText(missingPath, Encoding.UTF8);
    Console.WriteLine(missingText);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл не найден");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}