public class ElectronicSecretary
{
    // Attributes
    public UserRepository userRepositury;
    public EventRepository eventRepositury;
    public ContactRepository contactRepository;
    public DocumentRepository documentRepository;

    // Operations
    public bool login(string username, string password) // Добавил типы параметров
    {
        // Проверка логина и пароля
        return userRepositury.ValidateUser(username, password);
    }

    public void showMainMenu()
    {
        Console.WriteLine("=== Электронный секретарь ===");
        Console.WriteLine("1. Управление мероприятиями");
        Console.WriteLine("2. Управление контактами");
        Console.WriteLine("3. Работа с документами");
    }
    public void navigateTo(string section)
    {

    }
} 
