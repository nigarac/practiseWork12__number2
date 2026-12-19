using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var element in parent.Children.OfType<Elements.Elements>())
            {

                var book = element.CurrentBook;
                string genres = string.Join(", ", book.Genres.Select(g => g.Name));

                // Подставьте сюда реальные поля из класса Book:
                sb.AppendLine($"Название: {book.Name} | Год: {book.Year} | Жанр: {genres}");
            }
            string allText = sb.ToString();
            var dialog = new SaveFileDialog
            {
                Title = "Сохранить файл",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = ".txt",
                FileName = "data.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(dialog.FileName, allText, Encoding.UTF8);
                    MessageBox.Show("Файл сохранён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"Ошибка записи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
