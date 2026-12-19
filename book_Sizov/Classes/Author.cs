using System.Collections.Generic;

namespace book_Sizov.Classes
{
    public class Author
    {
        public int Id { get; set; }
        public string FIO { get; set; }

        public Author(int Id, string FIO)
        {
            this.Id = Id;
            this.FIO = FIO;
        }

        public static List<Author> AllAuthors()
        {
            return new List<Author>
            {
                new Author(1, "Виктор Пелевин"),
                new Author(2, "Александра Маринина"),
                new Author(3, "Ольга Герр")
            };
        }
    }
}
