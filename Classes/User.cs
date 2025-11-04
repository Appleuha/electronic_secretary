public class User
{
    // Attributes
    public int userID;
    public string username;
    public string password;
    public string name;

    public void User(int userID_, username_, password_, name_)
    {
        this.userID = userID_;
        this.username = username_;
        this.password = password_;
        this.name = name_;
    }

    // Operations
    public bool login(string password)
    {
        return this.password == password;
    }

    public void logout()
    {
        Console.WriteLine($"Пользователь {username} вышел из системы");
    }

    public string getName()
    {
        return name;
    }
}
