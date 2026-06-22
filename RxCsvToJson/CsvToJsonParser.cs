using System.IO;
using System.Linq;
using System.Text.Json;

namespace RxCsvToJson;

public class CsvToJsonParser(JsonSerializerOptions jsonOptions)
{
    public string Parse(string csvFilePath)
    {
        if (!File.Exists(csvFilePath))
        {
            throw new FileNotFoundException(csvFilePath);
        }
        
        var lines = File.ReadLines(csvFilePath).ToList();
        if (lines.Count == 0)
        {
            return "[]";
        }

        var headers = lines[0].Split(',');
        
        var jsonObjects = lines.Skip(1)
            .Select(line => line.Split(','))
            .Select(fields => headers.Zip(fields, (header, value) => new { header, value })
                .ToDictionary(item => item.header.Trim(), item => item.value.Trim()));
        
        return JsonSerializer.Serialize(jsonObjects, jsonOptions);
    }
}