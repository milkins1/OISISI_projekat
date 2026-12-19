using Oisisi.Core.Interfaces;

namespace Oisisi.Core.Utils;

public static class Storage
{
    public static string? DataDirectory { get; set; }
}

public class Storage<T> where T : ISerializable, new()
{
    private readonly string _filePath;
    private readonly Serializer<T> _serializer = new();

    public Storage(string fileName)
    {
        string directory = Storage.DataDirectory ?? Path.Combine("..", "..", "..", "Data");
        _filePath = Path.Combine(directory, fileName);
    }

    public List<T> Load()
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if(!File.Exists(_filePath))
        {
            FileStream fs = File.Create(_filePath);
            fs.Close();
        }

        IEnumerable<string> lines = File.ReadLines(_filePath);
        List<T> objects = _serializer.FromCSV(lines);

        return objects;
    }

    public void Save(List<T> objects)
    {
        string serializedObjects = _serializer.ToCSV(objects);
        using (StreamWriter sw = new StreamWriter(_filePath))
        {
            sw.Write(serializedObjects);
        }
    }
}
