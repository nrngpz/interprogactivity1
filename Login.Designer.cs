namespace gapz
{
    partial class Login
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
            btnlogin = new Button();
            txtpassword = new TextBox();
            txtusername = new TextBox();
            lblpassword = new Label();
            lblusername = new Label();
            SuspendLayout();
            // 
            // btnlogin
            // 
            btnlogin.BackColor = SystemColors.ControlDarkDark;
            btnlogin.Location = new Point(290, 208);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(232, 36);
            btnlogin.TabIndex = 9;
            btnlogin.Text = "LOGIN";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(290, 170);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(232, 23);
            txtpassword.TabIndex = 8;
            txtpassword.UseSystemPasswordChar = true;
            // 
            // txtusername
            // 
            txtusername.Location = new Point(290, 136);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(232, 23);
            txtusername.TabIndex = 7;
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Location = new Point(195, 173);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(60, 15);
            lblpassword.TabIndex = 6;
            lblpassword.Text = "Password:";
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Location = new Point(195, 139);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(63, 15);
            lblusername.TabIndex = 5;
            lblusername.Text = "Username:";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(lblpassword);
            Controls.Add(lblusername);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnlogin;
        private TextBox txtpassword;
        private TextBox txtusername;
        private Label lblpassword;
        private Label lblusername;
    }
}