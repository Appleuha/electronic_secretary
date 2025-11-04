public class Document
{
    // Attributes
    public int documentID;
    public string title;
    public string type;
    public DateTime creationDate;
    public User author;
    public DocumentStatus status;

    // Operations
    public  bool generateFromTemplate( Template)
    {
        return true;

    }

    public  bool save(FileFormat format)
    {
        return true;

    }

    public  bool sendToEmail(string email)
    {
        return true;

    }
} 
