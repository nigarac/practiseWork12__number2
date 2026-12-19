using System.Collections.Generic;
using System.Linq;
using book_Sizov.Classes;

namespace book_Sizov.Classes
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Genre> Genres { get; set; }
        public List<Author> Authors { get; set; }
        public int Year { get; set; }

        public Book(int Id, string Name, List<Genre> Genres, List<Author> Authors, int Year)
        {
            this.Id = Id;
            this.Name = Name;
            this.Genres = Genres;
            this.Authors = Authors;
            this.Year = Year;
        }

        public static List<Book> AllBook()
        {
            var genres = Genre.AllGenres();
            var authors = Author.AllAuthors();
            return new List<Book>
            {
                new Book(1, "Путешествие в Элевсин",
                    genres.FindAll(x => x.Id == 1), authors.FindAll(x => x.Id == 1), 2023),
                new Book(2, "Чапаев и Пустота",
                    genres.FindAll(x => x.Id == 1), authors.FindAll(x => x.Id == 1), 2008),
                new Book(3, "Дебютная постановка. Том 1",
                    genres.FindAll(x => x.Id == 2), authors.FindAll(x => x.Id == 2), 2023),
                new Book(4, "Дебютная постановка. Том 2",
                    genres.FindAll(x => x.Id == 2), authors.FindAll(x => x.Id == 2), 2023),
                new Book(5, "Охота на попаданку. Бракованная жена",
                    genres.FindAll(x => x.Id == 2 || x.Id == 3 || x.Id == 4),
                    authors.FindAll(x => x.Id == 3), 2022)
            };
        }

        public string ToGenres()
        {
            return string.Join(", ", Genres.Select(genre => genre.Name));
        }

        public string ToAuthors()
        {
            return string.Join(", ", Authors.Select(author => author.FIO));
        }
    }
}
