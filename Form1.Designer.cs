namespace LibraryManagementSystem
{
    partial class LoginForm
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
            lbl_title = new Label();
            lbl_username = new Label();
            lbl_password = new Label();
            txt_username = new TextBox();
            txt_password = new TextBox();
            btn_login = new Button();
            SuspendLayout();
             
            lbl_title.AutoSize = true;
            lbl_title.Location = new Point(30, 19);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(117, 15);
            lbl_title.TabIndex = 0;
            lbl_title.Text = "Library Management";
            
            lbl_username.AutoSize = true;
            lbl_username.Location = new Point(30, 79);
            lbl_username.Name = "lbl_username";
            lbl_username.Size = new Size(60, 15);
            lbl_username.TabIndex = 0;
            lbl_username.Text = "Username";
             
            lbl_password.AutoSize = true;
            lbl_password.Location = new Point(33, 139);
            lbl_password.Name = "lbl_password";
            lbl_password.Size = new Size(57, 15);
            lbl_password.TabIndex = 0;
            lbl_password.Text = "Password";
            
            txt_username.Location = new Point(169, 71);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(100, 23);
            txt_username.TabIndex = 1;
             
            txt_password.Location = new Point(169, 131);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(100, 23);
            txt_password.TabIndex = 1;
            txt_password.UseSystemPasswordChar = true;
            
            btn_login.Location = new Point(169, 205);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(75, 23);
            btn_login.TabIndex = 2;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(784, 461);
            Controls.Add(btn_login);
            Controls.Add(txt_password);
            Controls.Add(txt_username);
            Controls.Add(lbl_password);
            Controls.Add(lbl_username);
            Controls.Add(lbl_title);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_title;
        private Label lbl_username;
        private Label lbl_password;
        private TextBox txt_username;
        private TextBox txt_password;
        private Button btn_login;
    }
}
