using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace book_Sizov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {    
        List<Classes.Author> AllAuthors = Classes.Author.AllAuthors();
        List<Classes.Genre> AllGenres = Classes.Genre.AllGenres();
        List<Classes.Book> AllBook = Classes.Book.AllBook();

        public MainWindow()
        {
            InitializeComponent();
            AddAuthors();
            AddGenres();
            AddYears();
            CreateUI(AllBook);
        }
        public void CreateUI(List<Classes.Book> allBooks)
        {
            parent.Children.Clear();
            foreach (Classes.Book book in allBooks)
            {
                parent.Children.Add(new Elements.Elements(book));
            }
        }
        public void AddAuthors()
        {
            cbAuthors.Items.Add("Выберите ...");
            foreach (Classes.Author author in AllAuthors)
            {
                cbAuthors.Items.Add(author.FIO);
            }
        }
        public void AddGenres()
        {
            cbGenres.Items.Add("Выберите ...");
            foreach (Classes.Genre genre in AllGenres)
            {
                cbGenres.Items.Add(genre.Name);
            }
        }
        public void AddYears()
        {
            cbYear.Items.Add("Выберите ...");
            List<int> AllYears = new List<int>();
            foreach (Classes.Book Book in AllBook)
            {
                if (AllYears.Find(x => x == Book.Year) == 0)
                {
                    AllYears.Add(Book.Year);
                    cbYear.Items.Add(Book.Year);
                }
            }
        }

        private void Search_Book(object sender, KeyEventArgs e) =>
    Search();

        private void SelectAuthor(object sender, SelectionChangedEventArgs e) =>
            Search();

        /// <summary> Метод поиска и спортировки
        public void Search()
        {
            // Ищем книги при поиске
            List<Classes.Book> FindBook = AllBook.FindAll(x => x.Name.ToLower().Contains(tbSearch.Text.ToLower()));

            // Если выбран автор
            if (cbAuthors.SelectedIndex > 0)
            {
                // Ищем выбранного автора
                Classes.Author SelectAuthor = AllAuthors.Find(x => x.FIO == cbAuthors.SelectedItem.ToString());
                // Ищем выбранные книги
                FindBook = FindBook.FindAll(x => x.Authors.Find(y => y.Id == SelectAuthor.Id) != null);
            }
            // Если выбран жанр
            if (cbGenres.SelectedIndex > 0)
            {
                // Ищем выбранный жанр
                Classes.Genre SelectGender = AllGenres.Find(x => x.Name == cbGenres.SelectedItem.ToString());
                // Ищем выбранные книги
                FindBook = FindBook.FindAll(x => x.Genres.Find(y => y.Id == SelectGender.Id) != null);
            }
            // Если выбран год
            if (cbYear.SelectedIndex > 0)
                // Ищем выбранные книги
                FindBook = FindBook.FindAll(x => x.Year == Convert.ToInt32(cbYear.SelectedItem.ToString()));
            // Генерируем интерфейс
            CreateUI(FindBook);
        }

    }
}
