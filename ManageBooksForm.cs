using System;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class ManageBooksForm : Form
    {
        private Book selectedBook = null;
        private DashboardForm dashboard;
        private bool isLoggingOut = false;
        private BindingSource booksSource = new BindingSource();
        public ManageBooksForm(DashboardForm dashboard)
        {
            InitializeComponent();
            dgv_books.RowHeadersVisible = false;
            dgv_books.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_books.MultiSelect = false;
            dgv_books.AllowUserToAddRows = false;

            this.dashboard = dashboard;

            dgv_books.CellClick += dgv_books_CellClick;

            Button btn_logout = new Button();
            btn_logout.Text = "Logout";
            btn_logout.Location = new System.Drawing.Point(460, 257);
            btn_logout.Size = new System.Drawing.Size(90, 23);

            this.Controls.Add(btn_logout);
            btn_logout.Click += btn_logout_Click;

            DisplayBooks();
        }

        private void DisplayBooks()
        {
            booksSource.DataSource = null;
            booksSource.DataSource = LibraryData.Books;

            dgv_books.DataSource = booksSource;

            dashboard.UpdateTotalBooks();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_book_title.Text == "" ||
                txt_author.Text == "" ||
                txt_category.Text == "" ||
                txt_year.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!int.TryParse(txt_year.Text, out int year))
            {
                MessageBox.Show("Enter a valid year");
                return;
            }

            Book book = new Book();

            book.Id = LibraryData.Books.Count + 1;
            book.Title = txt_book_title.Text;
            book.Author = txt_author.Text;
            book.Category = txt_category.Text;
            book.Year = year;

            LibraryData.Books.Add(book);

            DisplayBooks();
            ClearFields();

            MessageBox.Show("Book added successfully");
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Please select a book");
                return;
            }

            LibraryData.Books.Remove(selectedBook);

            for (int i = 0; i < LibraryData.Books.Count; i++)
            {
                LibraryData.Books[i].Id = i + 1;
            }

            selectedBook = null;

            DisplayBooks();
            ClearFields();

            MessageBox.Show("Book deleted successfully");
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Please select a book");
                return;
            }

            if (txt_book_title.Text == "" ||
                txt_author.Text == "" ||
                txt_category.Text == "" ||
                txt_year.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!int.TryParse(txt_year.Text, out int year))
            {
                MessageBox.Show("Enter a valid year");
                return;
            }

            selectedBook.Title = txt_book_title.Text;
            selectedBook.Author = txt_author.Text;
            selectedBook.Category = txt_category.Text;
            selectedBook.Year = year;

            DisplayBooks();
            ClearFields();

            MessageBox.Show("Book updated successfully");
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgv_books.ClearSelection();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            var result = LibraryData.Books.Where(b =>
                b.Title.ToLower().Contains(txt_search.Text.ToLower()) ||
                b.Author.ToLower().Contains(txt_search.Text.ToLower())
            ).ToList();

            booksSource.DataSource = result;
            booksSource.ResetBindings(false);
        }

        private void ClearFields()
        {
            txt_book_title.Clear();
            txt_author.Clear();
            txt_category.Clear();
            txt_year.Clear();

            selectedBook = null;
        }

        private void dgv_books_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.RowIndex >= dgv_books.Rows.Count)
                return;

            if (dgv_books.Rows[e.RowIndex].IsNewRow)
                return;

            selectedBook =
                dgv_books.Rows[e.RowIndex].DataBoundItem as Book;

            if (selectedBook != null)
            {
                txt_book_title.Text = selectedBook.Title;
                txt_author.Text = selectedBook.Author;
                txt_category.Text = selectedBook.Category;
                txt_year.Text = selectedBook.Year.ToString();
            }
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            isLoggingOut = true;

            LoginForm login = new LoginForm();
            login.Show();

            dashboard.Close();
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (!isLoggingOut)
            {
                dashboard.Show();
                dashboard.UpdateTotalBooks();
            }
        }
    }
}