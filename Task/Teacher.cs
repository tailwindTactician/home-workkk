public class Teacher
{
    private string fullName;
    private string subject;
    private int experience;

    public Teacher()
    {
        
    }
    public Teacher(string name, string subject)
    {
        this.fullName = name;
        this.subject = subject;
    }

    public Teacher(string name, string subject, int experience)
    {
        this.fullName = name;
        this.subject = subject;
        this.experience = experience;
    }

    public void Teach()
    {
        Console.WriteLine($"{fullName} is teaching {subject}.");
    }
    public void SetExperience(int years)
    {
        this.experience = years;
    }
    public int GetExperience()
    {
        return experience;
    }
}
