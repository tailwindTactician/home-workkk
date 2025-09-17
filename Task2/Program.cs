Patient patient = new Patient("Anatoli Ivanovich", 30);
        Doctor doctor = new Doctor("Dr. Smirnov", "Therapist", 5);

        Console.WriteLine(doctor.TreatPatient(patient));
        Console.WriteLine(doctor.PerformMedicalExamination(patient));
        Console.WriteLine(doctor.PrescribeMedication(patient, "Antibiotics"));

        doctor.SetExperience(10);
        Console.WriteLine($"Doctor's experience: {doctor.GetExperience()} years");

        Console.WriteLine(patient.GetFullName());
        