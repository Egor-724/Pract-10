namespace Classs
{
    public abstract class Film
    {
        public string Name { get; set; }
        public int Duration { get; set; }
        public string AgeRating { get; set; }

        public abstract string FilmType { get; }

        public abstract void UpdateFilm(string name, int duration, string age);

        public override string ToString()
        {
            return $"{FilmType}: {Name}, {Duration} мин, Возраст: {AgeRating}+";
        }
    }
  public class FeatureFilm : Film
    {
        public override string FilmType => "Feature Film";

        public override void UpdateFilm(string name, int duration, string age)
        {
            Name = name;
            Duration = duration;
            AgeRating = age;
        }
    }

 public class DocumentaryFilm : Film
    {
        public override string FilmType => "Documentary";

        public override void UpdateFilm(string name, int duration, string age)
        {
            Name = name;
            Duration = duration;
            AgeRating = age;
        }
    }

    public class AnimatedFilm : Film
    {
        public override string FilmType => "Animation";

        public override void UpdateFilm(string name, int duration, string age)
        {
            Name = name;
            Duration = duration;
            AgeRating = age;
        }
    }

    public class Cinema
    {
        private List<Film> films = new List<Film>();

        public List<Film> Films => films;

        public void AddFilm(Film film)
        {
            films.Add(film);
        }

        public void UpdateFilm(int index, Film newFilm)
        {
            if (index >= 0 && index < films.Count)
            {
                films[index] = newFilm;
            }
        }

        public void RemoveFilm(int index)
        {
            if (index >= 0 && index < films.Count)
            {
                films.RemoveAt(index);
            }
        }
    }
}


