using System;
using System.IO;
using System.Reactive.Linq;
using System.Text.Json;
using RxCsvToJson;

Console.WriteLine("Введите путь к наблюдаемой папке:");
var folderToObserve = Console.ReadLine();

if (!Directory.Exists(folderToObserve))
{
    Console.WriteLine("Папка не найдена.");
    return;
}

var csvToJsonParser = new CsvToJsonParser(new JsonSerializerOptions()
{
    WriteIndented = true
});

var fsEvents = new RxFsEvents(folderToObserve);

var csvCreations = fsEvents
        .Where(e => e.ChangeType is 
            WatcherChangeTypes.Created
            or WatcherChangeTypes.Changed
            or WatcherChangeTypes.Renamed)
        .Where(e => Path.GetExtension(e.Name) == ".csv");

var subscription = csvCreations.Subscribe(
    onNext: e =>
    {
        Console.WriteLine($"Обнаружен CSV: {e.Name}");
        try
        {
            var json = csvToJsonParser.Parse(e.FullPath);
            var pathToJson = Path.ChangeExtension(e.FullPath, ".json");
            File.WriteAllText(pathToJson, json);
            Console.WriteLine($"\tJSON сохранён: {pathToJson}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\tОшибка при конвертации: {ex.Message}");
        }
    },
    onError: ex => Console.WriteLine($"Ошибка в потоке событий: {ex.Message}"));

Console.WriteLine("Начато наблюдение за папкой.\nНажмите Enter для завершения.");
Console.ReadLine();
subscription.Dispose();
Console.WriteLine("Наблюдение остановлено.");