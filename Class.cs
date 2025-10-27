namespace CoursSupDeVinci;

public class Class
{
    private Dictionary<int,Person> eleves;
    private string name;
    private string ecole;
    private string niveau;

    public Class(Dictionary<int,Person> eleves, string name, string ecole, string niveau)
    {
        this.Ecole =  ecole;
        this.Name = name;
        this.Eleves = eleves;
        this.Niveau = niveau;
    }
    public string Name
    {
        get => name;
        set => name = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Ecole
    {
        get => ecole;
        set => ecole = value ?? throw new ArgumentNullException(nameof(value));
    }
    
    public string Niveau
    {
        get => ecole;
        set => ecole = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Dictionary<int,Person> Eleves
    {
        get => eleves;
        set => eleves = value ?? throw new ArgumentNullException(nameof(value));
    }
}