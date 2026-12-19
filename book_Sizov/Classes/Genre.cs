using System.Collections.Generic;

namespace Book_Сизов.Classes
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Genre(int Id, string Name)
        {
            this.Id = Id;
            this.Name = Name;
        }

        public static List<Genre> AllGenres()
        {
            return new List<Genre>
            {
                new Genre(1, "Современная русская литература"),
                new Genre(2, "Современные детективы"),
                new Genre(3, "Любовное фэнтези"),
                new Genre(4, "Попаданцы"),
                new Genre(5, "Юмористическое фэнтези")
            };
        }
    }
}
