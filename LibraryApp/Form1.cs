using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;
using LibraryApp.EF_CORE;
namespace LibraryApp
{
    public partial class Form1 : Form
    {
        private readonly LibraryDB _context = new LibraryDB();
        public Form1()
        {
            InitializeComponent();
        }



        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            string genreName = textBoxGenre.Text.Trim();
            if (string.IsNullOrEmpty(genreName))
            {
                MessageBox.Show("Please enter a genre name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var res = _context.Genres.FirstOrDefault(g => g.Name == genreName);
            if (res != null)
            {
                MessageBox.Show("This genre already exists.", "Duplicate Genre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var genre = new Genre { Name = genreName };
            _context.Genres.Add(genre);
            _context.SaveChanges();
            LoadGenres();
            textBoxGenre.Clear();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGenres();
            LoadAuthors();
            LoadBooks();

        }

        private void LoadBooks()
        {
            var books = _context.Books.AsNoTracking().Include(b => b.Author).Include(b => b.Genre).OrderBy(b => b.Title).ToList();
            listBoxBook.DataSource = null;
            listBoxBook.DataSource = books;
        }

        private void LoadAuthors()
        {
            var authors = _context.Authors.AsNoTracking().OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToList();
            listBoxAuthor.DataSource = null;
            listBoxAuthor.DataSource = authors;
            comboBoxAuthors.DataSource = null;
            comboBoxAuthors.DataSource = authors.Select(a => new { a.Id, FullName = $"{a.FirstName} {a.LastName}" }).ToList();
            comboBoxAuthors.DisplayMember = "FullName";
            comboBoxAuthors.ValueMember = "Id";
        }

        private void LoadGenres()
        {
            var genres = _context.Genres.AsNoTracking().OrderBy(g => g.Name).ToList();
            listBoxGenre.DataSource = genres;
            listBoxGenre.DisplayMember = "Name";
            comboBoxGenres.DataSource = genres;
            comboBoxGenres.DisplayMember = "Name";
            comboBoxGenres.ValueMember = "Id";
        }

        private void btnRemoveGenre_Click(object sender, EventArgs e)
        {
            int k = listBoxGenre.SelectedIndex;
            if (k == -1)
            {
                MessageBox.Show("Please select a genre to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int sellId = ((Genre)listBoxGenre.SelectedItem).Id;
            var genre = _context.Genres.Find(sellId);
            if (genre == null)
            {
                MessageBox.Show("The selected genre was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                _context.Genres.Remove(genre);
                _context.SaveChanges();
                LoadGenres();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show("Cannot delete this genre because it is associated with existing books.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddAuth_Click(object sender, EventArgs e)
        {
            string firstname = textBoxFirstname.Text.Trim();
            string lastname = textBoxLastname.Text.Trim();
            if (string.IsNullOrWhiteSpace(firstname) || string.IsNullOrWhiteSpace(lastname))
            {
                MessageBox.Show("Please enter both first name and last name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtBirth.Text.Trim(), out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
            {
                MessageBox.Show("Please enter a valid birth year.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool exists = _context.Authors.Any(a => a.FirstName == firstname && a.LastName == lastname && a.BirthYear == birthYear);
            if (exists)
            {
                MessageBox.Show("This author already exists.", "Duplicate Author", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _context.Authors.Add(new Author { FirstName = firstname, LastName = lastname, BirthYear = birthYear });
            _context.SaveChanges();
            LoadAuthors();
            textBoxFirstname.Clear();
            textBoxLastname.Clear();
            txtBirth.Clear();
        }

        private void btnRemoveAuth_Click(object sender, EventArgs e)
        {
            if (listBoxAuthor.SelectedItem is not Author selectedAuthor)
            {
                MessageBox.Show("Please select an author to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var author = _context.Authors.Find(selectedAuthor.Id);
            if (author == null)
            {
                MessageBox.Show("The selected author was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                _context.Authors.Remove(author);
                _context.SaveChanges();
                LoadAuthors();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show("Cannot delete this author because it is associated with existing books.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            string title = textBoxTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a book title.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(textBoxPublish.Text.Trim(), out int pubYear) || pubYear < 1 || pubYear > DateTime.Now.Year)
            {
                MessageBox.Show("Please enter a valid publication year.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(textBoxPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (comboBoxAuthors.SelectedValue is not int authorId || comboBoxGenres.SelectedValue is not int genreId)
            {
                MessageBox.Show("Please select both an author and a genre.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _context.Books.Add(new Book
            {
                Title = title,
                PublicationYear = pubYear,
                Price = price,
                AuthorId = authorId,
                GenreId = genreId,
                IsAvailable = checkBoxAvalible.Checked
            });
            _context.SaveChanges();
            LoadBooks();
            textBoxTitle.Clear();
            textBoxPublish.Clear();
            textBoxPrice.Clear();
        }

        private void btnRemoveBook_Click(object sender, EventArgs e)
        {
            if (listBoxBook.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Please select a book to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var book = _context.Books.Find(selectedBook.Id);
            if (book == null)
            {
                MessageBox.Show("The selected book was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                LoadBooks();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show("An error occurred while trying to delete the book.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
