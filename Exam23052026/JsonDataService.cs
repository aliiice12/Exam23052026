using Newtonsoft.Json;
using System.IO;

namespace Exam23052026
{
    public class JsonDataService
    {
        private readonly string path = "expenses.json";
        // Загрузка

        public Data Load()
        {
            if (!File.Exists(path))
            {
                return new Data();
            }
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject <Data>(json);
        }

        // Сохранение

        public void Save(Data data)
        {
            string json =
                JsonConvert.SerializeObject(
                    data,
                    Formatting.Indented);

            File.WriteAllText(
                path,
                json);
        }
        public string GetPath()
        {
            return Path.GetFullPath(path);
        }
    }
}
