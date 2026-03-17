namespace gapz
{
    partial class Dashboard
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
            btnstudentlist = new Button();
            btnregisterstudent = new Button();
            SuspendLayout();
            // 
            // btnstudentlist
            // 
            btnstudentlist.BackColor = SystemColors.ActiveBorder;
            btnstudentlist.Location = new Point(433, 199);
            btnstudentlist.Name = "btnstudentlist";
            btnstudentlist.Size = new Size(282, 52);
            btnstudentlist.TabIndex = 3;
            btnstudentlist.Text = "STUDENT LIST";
            btnstudentlist.UseVisualStyleBackColor = false;
            btnstudentlist.Click += btnstudentlist_Click;
            // 
            // btnregisterstudent
            // 
            btnregisterstudent.BackColor = SystemColors.ActiveBorder;
            btnregisterstudent.Location = new Point(91, 199);
            btnregisterstudent.Name = "btnregisterstudent";
            btnregisterstudent.Size = new Size(282, 52);
            btnregisterstudent.TabIndex = 2;
            btnregisterstudent.Text = "REGISTER STUDENT";
            btnregisterstudent.UseVisualStyleBackColor = false;
            btnregisterstudent.Click += btnregisterstudent_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnstudentlist);
            Controls.Add(btnregisterstudent);
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnstudentlist;
        private Button btnregisterstudent;
    }
}