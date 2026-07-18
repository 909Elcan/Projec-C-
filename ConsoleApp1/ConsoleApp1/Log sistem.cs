using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ConsoleApp1
{

    public static class FileStorage
    {
       
        public static void SaveList<T>(string fileName, List<T> list)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(list, options);
            File.WriteAllText(fileName, json);
        }
        
        public static List<T> LoadList<T>(string fileName)
        {
            if (!File.Exists(fileName))
                return new List<T>();

            string json = File.ReadAllText(fileName);
            List<T>? data = JsonSerializer.Deserialize<List<T>>(json);

            return data ?? new List<T>();
        }
    }
}