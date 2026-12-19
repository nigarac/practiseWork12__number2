using System.Windows.Controls;

namespace book_Sizov.Elements
{
    /// <summary>
    /// Логика взаимодействия для Elements.xaml
    /// </summary>
    public partial class Elements : UserControl
    {
        public Classes.Book CurrentBook {  get; set; }
        public Elements(Classes.Book book)
        {

            InitializeComponent();
            CurrentBook = book;
            tbName.Text = $"Наименование: {book.Name} ({book.Year} г.)";
            tbGenre.Text = $"Жанр: {book.ToGenres()}";
            tbAuthor.Text = $"Автор: {book.ToAuthors()}";
        }


    }
}
