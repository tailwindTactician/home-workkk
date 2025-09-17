public class Actor
{
    private string fuullName;
    private int age;
    private string gender;
    private List<Movie> moviesPlayed;

    public Actor(string fuullName, int age, string gender)
    {
        this.fuullName = fuullName;
        this.age = age;
        this.gender = gender;
    }
    public void AddMovie(Movie movie)
    {
        if (moviesPlayed == null)
        {
            moviesPlayed = new List<Movie>();
        }
        moviesPlayed.Add(movie);
    }
    public List<Movie> GetMovies()
    {
        return moviesPlayed;
    }
    public void SetAge(int age)
    {
        this.age = age;
    }
    public int GetAge()
    {
        return age;
    }
    public void SetGender(string genderes)
    {
        this.gender = genderes;
    }
    public string GetGender()
    {
        return gender;

    }
}