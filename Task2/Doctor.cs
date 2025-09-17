public class Doctor
{
    private string fullname;
    private string specialty;
    private int experience;
    private List<string> patients;

    public Doctor()
    {

    }
    public Doctor(string fullname, string specialty)
    {
        this.fullname = fullname;
        this.specialty = specialty;
    }
    public Doctor(string fullname, string specialty, int experience)
    {
        this.fullname = fullname;
        this.specialty = specialty;
        this.experience = experience;
    }
    public string TreatPatient(Patient patient)
    {
        return $"Doctor {fullname} is treating patient {patient}.";
    }
    public string PerformMedicalExamination(Patient patient)
    {
        return $"Doctor {fullname} is performing a medical examination on patient {patient}.";
    }
    public string PrescribeMedication(Patient patient, string medication)
    {
        return $"Doctor {fullname} is prescribing {medication} to patient {patient}.";
    }
    public void SetExperience(int years)
    {
        experience = years;
    }
    public int GetExperience()
    {
        return experience;
    }
}