using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

            btn_logout.Visible = false;

            UpdateTotalBooks();
        }

        public void UpdateTotalBooks()
        {
            ibi_total_books.Text =
                "Total Books: " + LibraryData.Books.Count;
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();

            this.Close();
        }

        private void btn_manage_books_Click(object sender, EventArgs e)
        {
            ManageBooksForm manageBooks = new ManageBooksForm(this);

            this.Hide();
            manageBooks.Show();
        }
    }
}