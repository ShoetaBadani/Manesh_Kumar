using System.Text.Json;

namespace VPLAssistPlus
{
    public static class JsonStorage
    {
        private const string FileName = "students.json";

        public static void Save(List<Student> students)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(students, options);
                File.WriteAllText(FileName, jsonString);
            }
            catch (Exception ex)
            {
                // In a real app, we might log this. 
                // For now, we propagate or handle in UI if critical.
                throw new IOException($"Failed to save data: {ex.Message}");
            }
        }

        public static List<Student> Load()
        {
            if (!File.Exists(FileName))
            {
                return new List<Student>();
            }

            try
            {
                string jsonString = File.ReadAllText(FileName);
                if (string.IsNullOrWhiteSpace(jsonString))
                    return new List<Student>();

                var data = JsonSerializer.Deserialize<List<Student>>(jsonString);
                return data ?? new List<Student>();
            }
            catch
            {
                // If JSON is corrupt, return empty list to prevent crash
                return new List<Student>();
            }
        }
    }
}
