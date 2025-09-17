public class Patient
{
    private string fullname;
    private int age;
    private List<string> medicalHistory;

    public Patient(string fullname, int age)
    {
        this.fullname = fullname;
        this.age = age;
    }
    public string GetFullName()
    {
        return fullname;

    }
    public void AddMedicalRecord(string record)
    {
        if (medicalHistory == null)
        {
            medicalHistory = new List<string>();
        }
        medicalHistory.Add(record);
    }
    public List<string> GetMedicalHistory()
    {
        return medicalHistory;
    }

}