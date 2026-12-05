namespace LibraryManagementSystem
{
    partial class ManageBooksForm
    {
       
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lbl_title = new Label();
            lbl_book_title = new Label();
            lbl_author = new Label();
            lbl_category = new Label();
            lbl_year = new Label();
            lbl_search = new Label();
            txt_book_title = new TextBox();
            txt_author = new TextBox();
            txt_category = new TextBox();
            txt_search = new TextBox();
            txt_year = new TextBox();
            btn_clear = new Button();
            btn_delete = new Button();
            btn_update = new Button();
            btn_add = new Button();
            dgv_books = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ((System.ComponentModel.ISupportInitialize)dgv_books).BeginInit();
            SuspendLayout();
            
            lbl_title.AutoSize = true;
            lbl_title.Location = new Point(42, 12);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(85, 15);
            lbl_title.TabIndex = 0;
            lbl_title.Text = "Manage Books";
            
            lbl_book_title.AutoSize = true;
            lbl_book_title.Location = new Point(42, 61);
            lbl_book_title.Name = "lbl_book_title";
            lbl_book_title.Size = new Size(59, 15);
            lbl_book_title.TabIndex = 0;
            lbl_book_title.Text = "Book Title";
            
            lbl_author.AutoSize = true;
            lbl_author.Location = new Point(42, 104);
            lbl_author.Name = "lbl_author";
            lbl_author.Size = new Size(44, 15);
            lbl_author.TabIndex = 0;
            lbl_author.Text = "Author";
             
            lbl_category.AutoSize = true;
            lbl_category.Location = new Point(42, 140);
            lbl_category.Name = "lbl_category";
            lbl_category.Size = new Size(55, 15);
            lbl_category.TabIndex = 0;
            lbl_category.Text = "Category";
            
            lbl_year.AutoSize = true;
            lbl_year.Location = new Point(42, 181);
            lbl_year.Name = "lbl_year";
            lbl_year.Size = new Size(29, 15);
            lbl_year.TabIndex = 0;
            lbl_year.Text = "Year";
             
            lbl_search.AutoSize = true;
            lbl_search.Location = new Point(42, 229);
            lbl_search.Name = "lbl_search";
            lbl_search.Size = new Size(42, 15);
            lbl_search.TabIndex = 0;
            lbl_search.Text = "Search";
            
            txt_book_title.Location = new Point(218, 53);
            txt_book_title.Name = "txt_book_title";
            txt_book_title.Size = new Size(100, 23);
            txt_book_title.TabIndex = 1;
             
            txt_author.Location = new Point(218, 96);
            txt_author.Name = "txt_author";
            txt_author.Size = new Size(100, 23);
            txt_author.TabIndex = 1;
           
            txt_category.Location = new Point(218, 132);
            txt_category.Name = "txt_category";
            txt_category.Size = new Size(100, 23);
            txt_category.TabIndex = 1;
             
            txt_search.Location = new Point(218, 221);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(100, 23);
            txt_search.TabIndex = 1;
            txt_search.TextChanged += txt_search_TextChanged;
            
            txt_year.Location = new Point(218, 178);
            txt_year.Name = "txt_year";
            txt_year.Size = new Size(100, 23);
            txt_year.TabIndex = 1;
            
            btn_clear.Location = new Point(299, 257);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(75, 23);
            btn_clear.TabIndex = 2;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            
            btn_delete.Location = new Point(218, 257);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(75, 23);
            btn_delete.TabIndex = 2;
            btn_delete.Text = "Delete Book";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
             
            btn_update.Location = new Point(106, 257);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(75, 23);
            btn_update.TabIndex = 2;
            btn_update.Text = "Update Book";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
             
            btn_add.Location = new Point(12, 257);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(75, 23);
            btn_add.TabIndex = 2;
            btn_add.Text = "Add Book";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            
            dgv_books.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_books.Location = new Point(12, 301);
            dgv_books.Name = "dgv_books";
            dgv_books.Size = new Size(558, 126);
            dgv_books.TabIndex = 3;
            
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
          
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1084, 611);
            Controls.Add(dgv_books);
            Controls.Add(btn_add);
            Controls.Add(btn_update);
            Controls.Add(btn_delete);
            Controls.Add(btn_clear);
            Controls.Add(txt_year);
            Controls.Add(txt_search);
            Controls.Add(txt_category);
            Controls.Add(txt_author);
            Controls.Add(txt_book_title);
            Controls.Add(lbl_search);
            Controls.Add(lbl_year);
            Controls.Add(lbl_category);
            Controls.Add(lbl_author);
            Controls.Add(lbl_book_title);
            Controls.Add(lbl_title);
            Name = "ManageBooksForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Books";
            ((System.ComponentModel.ISupportInitialize)dgv_books).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_title;
        private Label lbl_book_title;
        private Label lbl_author;
        private Label lbl_category;
        private Label lbl_year;
        private Label lbl_search;
        private TextBox txt_book_title;
        private TextBox txt_author;
        private TextBox txt_category;
        private TextBox txt_search;
        private TextBox txt_year;
        private Button btn_clear;
        private Button btn_delete;
        private Button btn_update;
        private Button btn_add;
        private DataGridView dgv_books;
        private ContextMenuStrip contextMenuStrip1;
    }
}