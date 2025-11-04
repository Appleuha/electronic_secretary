public class User
{
    // Attributes
    public int userID;
    public string username;
    public string password;
    public string Name;

    // Operations
    public bool login(string password)
    {
        return this.password == password;
    }

    public void logout()
    {
        Console.WriteLine($"Пользователь {username} вышел из системы");
    }
}
