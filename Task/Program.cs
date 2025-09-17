
    
        Teacher t1 = new Teacher("Alijon", "C#", 10);
        t1.Teach(); 
        Console.WriteLine("Experience: " + t1.GetExperience()); 

        Teacher t2 = new Teacher("Shamsiddin", "Phayton");
        t2.SetExperience(5);
        t2.Teach(); 
        Console.WriteLine("Experience: " + t2.GetExperience());  
