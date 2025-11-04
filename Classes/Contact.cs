public class Contact
{
    // Attributes
    public int contactID;
    public string lastName;
    public string firstname;
    public string middleName;
    public string company;
    public string phonenumber;
    public DateTime birthDate;

    public string getFullName()
    {
        return $"{lastName} {firstname} {middleName}".Trim();
    }
} 
