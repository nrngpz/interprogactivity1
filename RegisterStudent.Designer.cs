namespace gapz
{
    partial class RegisterStudent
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
            lblstudreg = new Label();
            lblfirstname = new Label();
            lbllastname = new Label();
            lblcourse = new Label();
            lblsection = new Label();
            lblage = new Label();
            txtfirstname = new TextBox();
            txtlastname = new TextBox();
            txtage = new TextBox();
            cmbcourse = new ComboBox();
            cmbsection = new ComboBox();
            btnsaverecord = new Button();
            SuspendLayout();
            // 
            // lblstudreg
            // 
            lblstudreg.AutoSize = true;
            lblstudreg.Location = new Point(289, 57);
            lblstudreg.Name = "lblstudreg";
            lblstudreg.Size = new Size(194, 15);
            lblstudreg.TabIndex = 0;
            lblstudreg.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Location = new Point(236, 101);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(67, 15);
            lblfirstname.TabIndex = 1;
            lblfirstname.Text = "First Name:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.Location = new Point(236, 137);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(66, 15);
            lbllastname.TabIndex = 2;
            lbllastname.Text = "Last Name:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Location = new Point(236, 179);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(47, 15);
            lblcourse.TabIndex = 3;
            lblcourse.Text = "Course:";
            // 
            // lblsection
            // 
            lblsection.AutoSize = true;
            lblsection.Location = new Point(236, 218);
            lblsection.Name = "lblsection";
            lblsection.Size = new Size(49, 15);
            lblsection.TabIndex = 4;
            lblsection.Text = "Section:";
            // 
            // lblage
            // 
            lblage.AutoSize = true;
            lblage.Location = new Point(236, 258);
            lblage.Name = "lblage";
            lblage.Size = new Size(31, 15);
            lblage.TabIndex = 5;
            lblage.Text = "Age:";
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(305, 93);
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(208, 23);
            txtfirstname.TabIndex = 6;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(305, 129);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(208, 23);
            txtlastname.TabIndex = 7;
            // 
            // txtage
            // 
            txtage.Location = new Point(305, 250);
            txtage.Name = "txtage";
            txtage.Size = new Size(208, 23);
            txtage.TabIndex = 8;
            // 
            // cmbcourse
            // 
            cmbcourse.FormattingEnabled = true;
            cmbcourse.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cmbcourse.Location = new Point(305, 171);
            cmbcourse.Name = "cmbcourse";
            cmbcourse.Size = new Size(208, 23);
            cmbcourse.TabIndex = 9;
            // 
            // cmbsection
            // 
            cmbsection.FormattingEnabled = true;
            cmbsection.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cmbsection.Location = new Point(305, 210);
            cmbsection.Name = "cmbsection";
            cmbsection.Size = new Size(208, 23);
            cmbsection.TabIndex = 10;
            // 
            // btnsaverecord
            // 
            btnsaverecord.BackColor = SystemColors.ControlDarkDark;
            btnsaverecord.Location = new Point(305, 300);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(208, 44);
            btnsaverecord.TabIndex = 11;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = false;
            btnsaverecord.Click += btnsaverecord_Click;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnsaverecord);
            Controls.Add(cmbsection);
            Controls.Add(cmbcourse);
            Controls.Add(txtage);
            Controls.Add(txtlastname);
            Controls.Add(txtfirstname);
            Controls.Add(lblage);
            Controls.Add(lblsection);
            Controls.Add(lblcourse);
            Controls.Add(lbllastname);
            Controls.Add(lblfirstname);
            Controls.Add(lblstudreg);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblstudreg;
        private Label lblfirstname;
        private Label lbllastname;
        private Label lblcourse;
        private Label lblsection;
        private Label lblage;
        private TextBox txtfirstname;
        private TextBox txtlastname;
        private TextBox txtage;
        private ComboBox cmbcourse;
        private ComboBox cmbsection;
        private Button btnsaverecord;
    }
}