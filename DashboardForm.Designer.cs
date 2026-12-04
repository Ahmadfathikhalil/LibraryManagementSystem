namespace LibraryManagementSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_title = new Label();
            ibi_welcome = new Label();
            ibi_total_books = new Label();
            btn_manage_books = new Button();
            btn_logout = new Button();
            SuspendLayout();
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.Location = new Point(46, 15);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(197, 20);
            lbl_title.TabIndex = 0;
            lbl_title.Text = "Library Management System";
            // 
            // ibi_welcome
            // 
            ibi_welcome.AutoSize = true;
            ibi_welcome.Location = new Point(46, 76);
            ibi_welcome.Name = "ibi_welcome";
            ibi_welcome.Size = new Size(163, 20);
            ibi_welcome.TabIndex = 0;
            ibi_welcome.Text = "Welcome to the Library";
            // 
            // ibi_total_books
            // 
            ibi_total_books.AutoSize = true;
            ibi_total_books.Location = new Point(46, 131);
            ibi_total_books.Name = "ibi_total_books";
            ibi_total_books.Size = new Size(101, 20);
            ibi_total_books.TabIndex = 0;
            ibi_total_books.Text = "Total Books: 0";
            // 
            // btn_manage_books
            // 
            btn_manage_books.Location = new Point(161, 180);
            btn_manage_books.Margin = new Padding(3, 4, 3, 4);
            btn_manage_books.Name = "btn_manage_books";
            btn_manage_books.Size = new Size(86, 31);
            btn_manage_books.TabIndex = 1;
            btn_manage_books.Text = "Manage Books";
            btn_manage_books.UseVisualStyleBackColor = true;
            btn_manage_books.Click += btn_manage_books_Click;
            // 
            // btn_logout
            // 
            btn_logout.Location = new Point(126, 231);
            btn_logout.Name = "btn_logout";
            btn_logout.Size = new Size(96, 35);
            btn_logout.TabIndex = 1;
            btn_logout.Text = "\tLogout";
            btn_logout.UseVisualStyleBackColor = true;
            btn_logout.Click += btn_logout_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1125, 748);
            Controls.Add(btn_logout);
            Controls.Add(btn_manage_books);
            Controls.Add(ibi_total_books);
            Controls.Add(ibi_welcome);
            Controls.Add(lbl_title);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_title;
        private Label ibi_welcome;
        private Label ibi_total_books;
        private Button btn_manage_books;
        private Button btn_logout;
    }
}