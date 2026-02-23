using Newtonsoft.Json;
using PersonApi.Models;

namespace PersonApi.Services
{
    public sealed class FileManager
    {
        private static readonly Lazy<FileManager> _instance =
            new Lazy<FileManager>(() => new FileManager());

        private readonly string _filePath = "personData.json";
        private readonly object _lock = new object();

        public static FileManager Instance => _instance.Value;

        private FileManager()
        {
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        public List<Person> GetAll()
        {
            lock (_lock)
            {
                var json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<Person>>(json) ?? new List<Person>();
            }
        }

        public Person GetById(string id)
        {
            return GetAll().FirstOrDefault(p => p.Id == id);
        }

        public void Save(List<Person> persons)
        {
            lock (_lock)
            {
                var json = JsonConvert.SerializeObject(persons, Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }
        }

        public void Add(Person person)
        {
            var persons = GetAll();
            persons.Add(person);
            Save(persons);
        }

        public void Update(Person person)
        {
            var persons = GetAll();
            var index = persons.FindIndex(p => p.Id == person.Id);

            if (index >= 0)
            {
                persons[index] = person;
                Save(persons);
            }
        }

        public void Delete(string id)
        {
            var persons = GetAll();
            var person = persons.FirstOrDefault(p => p.Id == id);

            if (person != null)
            {
                persons.Remove(person);
                Save(persons);
            }
        }
    }
}