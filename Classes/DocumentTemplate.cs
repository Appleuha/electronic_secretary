public class DocumentTemplate
{
    public int templateID;
    public string name;

    // Добавил конструктор для удобства
    public DocumentTemplate(int id, string templateName)
    {
        templateID = id;
        name = templateName;
    }
}
