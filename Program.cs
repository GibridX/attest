using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

public interface IEntity
{
    int Id { get; set; }
    string Name { get; set; }
}

public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    protected BaseEntity(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Client : BaseEntity
{
    public string Email { get; set; }
    public string Phone { get; set; }
    
    public Client(int id, string name, string email, string phone) 
        : base(id, name)
    {
        Email = email;
        Phone = phone;
    }
}

public class Equipment : BaseEntity
{
    public string Type { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    
    public Equipment(int id, string name, string type, decimal price) 
        : base(id, name)
    {
        Type = type;
        Price = price;
        IsAvailable = true;
    }
}

public class PhotoSession : BaseEntity
{
    public int ClientId { get; set; }
    public DateTime Date { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; }
    
    public PhotoSession(int id, string name, int clientId, DateTime date, decimal price) 
        : base(id, name)
    {
        ClientId = clientId;
        Date = date;
        Price = price;
        Status = "Запланирована";
    }
}

public class StudioData
{
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Equipment> Equipment { get; set; } = new List<Equipment>();
    public List<PhotoSession> Sessions { get; set; } = new List<PhotoSession>();
}

public class PhotoStudioManager
{
    private StudioData data;
    private string dataFile = "data.json";
    
    public PhotoStudioManager()
    {
        data = new StudioData();
        LoadData();
    }

    private void SaveData()
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
            };
            
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(dataFile, json);
            Console.WriteLine("Данные сохранены");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения: {ex.Message}");
        }
    }

    private void LoadData()
    {
        try
        {
            if (File.Exists(dataFile))
            {
                string json = File.ReadAllText(dataFile);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var options = new JsonSerializerOptions 
                    { 
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    
                    var loadedData = JsonSerializer.Deserialize<StudioData>(json, options);
                    if (loadedData != null)
                    {
                        data = loadedData;
                        Console.WriteLine("Данные загружены");
                        return;
                    }
                }
            }
            
            data = new StudioData();
            Console.WriteLine("Созданы новые данные");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки: {ex.Message}");
            data = new StudioData();
        }
        finally
        {
            data.Clients ??= new List<Client>();
            data.Equipment ??= new List<Equipment>();
            data.Sessions ??= new List<PhotoSession>();
        }
    }

    public void AddClient(string name, string email, string phone)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");
                
            int id = data.Clients.Count > 0 ? data.Clients[^1].Id + 1 : 1;
            data.Clients.Add(new Client(id, name, email, phone));
            SaveData();
            Console.WriteLine("Клиент добавлен");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    
    public void ListClients()
    {
        Console.WriteLine("\n--- КЛИЕНТЫ ---");
        if (data.Clients.Count == 0)
        {
            Console.WriteLine("Клиентов нет");
            return;
        }
        
        foreach (var client in data.Clients)
        {
            Console.WriteLine($"{client.Id}: {client.Name} - {client.Email} - {client.Phone}");
        }
    }

    public void AddEquipment(string name, string type, decimal price)
    {
        try
        {
            int id = data.Equipment.Count > 0 ? data.Equipment[^1].Id + 1 : 1;
            data.Equipment.Add(new Equipment(id, name, type, price));
            SaveData();
            Console.WriteLine("Оборудование добавлено");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    
    public void ListEquipment()
    {
        Console.WriteLine("\n--- ОБОРУДОВАНИЕ ---");
        if (data.Equipment.Count == 0)
        {
            Console.WriteLine("Оборудования нет");
            return;
        }
        
        foreach (var item in data.Equipment)
        {
            string available = item.IsAvailable ? "доступно" : "недоступно";
            Console.WriteLine($"{item.Id}: {item.Name} ({item.Type}) - {item.Price}₽ - {available}");
        }
    }

    public void AddSession(string name, int clientId, DateTime date, decimal price)
    {
        try
        {
            var client = data.Clients.Find(c => c.Id == clientId);
            if (client == null)
            {
                Console.WriteLine("Клиент не найден");
                return;
            }
            
            int id = data.Sessions.Count > 0 ? data.Sessions[^1].Id + 1 : 1;
            data.Sessions.Add(new PhotoSession(id, name, clientId, date, price));
            SaveData();
            Console.WriteLine("Фотосессия добавлена");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    
    public void ListSessions()
    {
        Console.WriteLine("\n--- ФОТОСЕССИИ ---");
        if (data.Sessions.Count == 0)
        {
            Console.WriteLine("Фотосессий нет");
            return;
        }
        
        foreach (var session in data.Sessions)
        {
            var client = data.Clients.Find(c => c.Id == session.ClientId);
            Console.WriteLine($"{session.Id}: {session.Name} - Клиент: {client?.Name} - {session.Date:dd.MM.yyyy} - {session.Price}₽");
        }
    }

    public void SearchClients(string search)
    {
        var results = data.Clients.FindAll(c => 
            c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            c.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            c.Phone.Contains(search, StringComparison.OrdinalIgnoreCase));
        
        Console.WriteLine($"\n--- РЕЗУЛЬТАТЫ ПОИСКА ({results.Count}) ---");
        foreach (var client in results)
        {
            Console.WriteLine($"{client.Id}: {client.Name} - {client.Email} - {client.Phone}");
        }
    }

    public void DeleteClient(int id)
    {
        try
        {
            var client = data.Clients.Find(c => c.Id == id);
            if (client != null)
            {
                data.Clients.Remove(client);
                SaveData();
                Console.WriteLine("Клиент удален");
            }
            else
            {
                Console.WriteLine("Клиент не найден");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
    
    public void ShowStats()
    {
        Console.WriteLine("\n--- СТАТИСТИКА ---");
        Console.WriteLine($"Клиентов: {data.Clients.Count}");
        Console.WriteLine($"Оборудования: {data.Equipment.Count}");
        Console.WriteLine($"Фотосессий: {data.Sessions.Count}");
        
        decimal totalRevenue = 0;
        foreach (var session in data.Sessions)
        {
            totalRevenue += session.Price;
        }
        Console.WriteLine($"Общий доход: {totalRevenue}₽");
    }

    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== ФОТОСТУДИЯ ===");
            Console.WriteLine("1. Добавить клиента");
            Console.WriteLine("2. Список клиентов");
            Console.WriteLine("3. Добавить оборудование");
            Console.WriteLine("4. Список оборудования");
            Console.WriteLine("5. Добавить фотосессию");
            Console.WriteLine("6. Список фотосессий");
            Console.WriteLine("7. Поиск клиентов");
            Console.WriteLine("8. Удалить клиента");
            Console.WriteLine("9. Статистика");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите: ");
            
            string? choice = Console.ReadLine();
            
            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Имя: ");
                        string? name = Console.ReadLine();
                        Console.Write("Email: ");
                        string? email = Console.ReadLine();
                        Console.Write("Телефон: ");
                        string? phone = Console.ReadLine();
                        AddClient(name, email, phone);
                        break;
                        
                    case "2":
                        ListClients();
                        break;
                        
                    case "3":
                        Console.Write("Название: ");
                        string? eqName = Console.ReadLine();
                        Console.Write("Тип: ");
                        string? type = Console.ReadLine();
                        Console.Write("Цена: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal price))
                            AddEquipment(eqName, type, price);
                        else
                            Console.WriteLine("Неверный формат цены");
                        break;
                        
                    case "4":
                        ListEquipment();
                        break;
                        
                    case "5":
                        Console.Write("Название сессии: ");
                        string? sessionName = Console.ReadLine();
                        Console.Write("ID клиента: ");
                        if (int.TryParse(Console.ReadLine(), out int clientId))
                        {
                            Console.Write("Дата (гггг-мм-дд): ");
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
                            {
                                Console.Write("Цена: ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal sessionPrice))
                                    AddSession(sessionName, clientId, date, sessionPrice);
                                else
                                    Console.WriteLine("Неверный формат цены");
                            }
                            else
                            {
                                Console.WriteLine("Неверный формат даты");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Неверный формат ID");
                        }
                        break;
                        
                    case "6":
                        ListSessions();
                        break;
                        
                    case "7":
                        Console.Write("Поиск: ");
                        string? search = Console.ReadLine();
                        SearchClients(search);
                        break;
                        
                    case "8":
                        Console.Write("ID клиента для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                            DeleteClient(deleteId);
                        else
                            Console.WriteLine("Неверный формат ID");
                        break;
                        
                    case "9":
                        ShowStats();
                        break;
                        
                    case "0":
                        Console.WriteLine("Выход...");
                        return;
                        
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        PhotoStudioManager manager = new PhotoStudioManager();
        manager.ShowMenu();
    }
}