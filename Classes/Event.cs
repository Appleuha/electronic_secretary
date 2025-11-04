
public class Event
{
    // Attributes
    public int eventID;
    public string title;
    public DateTime dateTime;
    public string location;
    public string description;
    public EventType type;
    public Priority priority;
    public List<int> participants = new List<int>();

    public void setTitle(string inputTitle)
    {
        title = inputTitle;
    }

    // Operations
    public void setRemember(DateTime reminderTime) 
    {
        Console.WriteLine($"Напоминание установлено на: {reminderTime}");
    }

    public void addParticipant(int contactID)
    {
        participants.Add(contactID);
        Console.WriteLine($"Участник {contactID} добавлен к мероприятию");
    }

    public void removeParticipant(int contactID)
    {
        participants.Remove(contactID);
        Console.WriteLine($"Участник {contactID} удален из мероприятия");
    }
}
