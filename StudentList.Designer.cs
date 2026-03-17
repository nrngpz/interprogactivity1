namespace gapz
{
    partial class StudentList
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
            lblstudmaslist = new Label();
            txtSearch = new TextBox();
            btnsearch = new Button();
            dgvStudents = new DataGridView();
            btnrefresh = new Button();
            btnsaverecord = new Button();
            cmbsection = new ComboBox();
            cmbcourse = new ComboBox();
            TextBox3 = new TextBox();
            txtlastname = new TextBox();
            txtfirstname = new TextBox();
            lblsection = new Label();
            lblcourse = new Label();
            lbllastname = new Label();
            lblfirstname = new Label();
            lblstudreg = new Label();
            txtid = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btndelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblstudmaslist
            // 
            lblstudmaslist.AutoSize = true;
            lblstudmaslist.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblstudmaslist.Location = new Point(57, 66);
            lblstudmaslist.Name = "lblstudmaslist";
            lblstudmaslist.Size = new Size(138, 15);
            lblstudmaslist.TabIndex = 0;
            lblstudmaslist.Text = "STUDENT MASTER LIST";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(57, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(170, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnsearch
            // 
            btnsearch.Location = new Point(233, 93);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(98, 23);
            btnsearch.TabIndex = 2;
            btnsearch.Text = "SEARCH";
            btnsearch.UseVisualStyleBackColor = true;
            btnsearch.Click += btnsearch_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(57, 144);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(371, 258);
            dgvStudents.TabIndex = 3;
            dgvStudents.CellClick += dgvStudents_CellClick;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            // 
            // btnrefresh
            // 
            btnrefresh.Location = new Point(342, 66);
            btnrefresh.Name = "btnrefresh";
            btnrefresh.Size = new Size(86, 23);
            btnrefresh.TabIndex = 4;
            btnrefresh.Text = "REFRESH";
            btnrefresh.UseVisualStyleBackColor = true;
            btnrefresh.Click += btnrefresh_Click;
            // 
            // btnsaverecord
            // 
            btnsaverecord.BackColor = SystemColors.ControlDarkDark;
            btnsaverecord.Location = new Point(539, 351);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(208, 44);
            btnsaverecord.TabIndex = 22;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = false;
            btnsaverecord.Click += btnsaverecord_Click;
            // 
            // cmbsection
            // 
            cmbsection.FormattingEnabled = true;
            cmbsection.Location = new Point(539, 261);
            cmbsection.Name = "cmbsection";
            cmbsection.Size = new Size(208, 23);
            cmbsection.TabIndex = 21;
            cmbsection.SelectedIndexChanged += cmbsection_SelectedIndexChanged;
            // 
            // cmbcourse
            // 
            cmbcourse.FormattingEnabled = true;
            cmbcourse.Location = new Point(539, 222);
            cmbcourse.Name = "cmbcourse";
            cmbcourse.Size = new Size(208, 23);
            cmbcourse.TabIndex = 20;
            cmbcourse.SelectedIndexChanged += cmbcourse_SelectedIndexChanged;
            // 
            // TextBox3
            // 
            TextBox3.Location = new Point(539, 301);
            TextBox3.Name = "TextBox3";
            TextBox3.Size = new Size(208, 23);
            TextBox3.TabIndex = 19;
            TextBox3.TextChanged += textBox3_TextChanged;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(539, 180);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(208, 23);
            txtlastname.TabIndex = 18;
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(539, 144);
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(208, 23);
            txtfirstname.TabIndex = 17;
            txtfirstname.TextChanged += txtfirstname_TextChanged;
            // 
            // lblsection
            // 
            lblsection.AutoSize = true;
            lblsection.Location = new Point(484, 269);
            lblsection.Name = "lblsection";
            lblsection.Size = new Size(49, 15);
            lblsection.TabIndex = 16;
            lblsection.Text = "Section:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Location = new Point(486, 230);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(47, 15);
            lblcourse.TabIndex = 15;
            lblcourse.Text = "Course:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.Location = new Point(470, 188);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(66, 15);
            lbllastname.TabIndex = 14;
            lbllastname.Text = "Last Name:";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Location = new Point(470, 152);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(67, 15);
            lblfirstname.TabIndex = 13;
            lblfirstname.Text = "First Name:";
            // 
            // lblstudreg
            // 
            lblstudreg.AutoSize = true;
            lblstudreg.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblstudreg.Location = new Point(539, 70);
            lblstudreg.Name = "lblstudreg";
            lblstudreg.Size = new Size(195, 15);
            lblstudreg.TabIndex = 12;
            lblstudreg.Text = "UPDATE STUDENT INFORMATION";
            // 
            // txtid
            // 
            txtid.Location = new Point(539, 103);
            txtid.Name = "txtid";
            txtid.Size = new Size(208, 23);
            txtid.TabIndex = 24;
            txtid.UseWaitCursor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(512, 111);
            label2.Name = "label2";
            label2.Size = new Size(21, 15);
            label2.TabIndex = 23;
            label2.Text = "ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(502, 309);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 25;
            label3.Text = "Age:";
            // 
            // btndelete
            // 
            btndelete.BackColor = SystemColors.ControlDarkDark;
            btndelete.Location = new Point(539, 401);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(208, 44);
            btndelete.TabIndex = 26;
            btndelete.Text = "DELETE";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btndelete);
            Controls.Add(label3);
            Controls.Add(txtid);
            Controls.Add(label2);
            Controls.Add(btnsaverecord);
            Controls.Add(cmbsection);
            Controls.Add(cmbcourse);
            Controls.Add(TextBox3);
            Controls.Add(txtlastname);
            Controls.Add(txtfirstname);
            Controls.Add(lblsection);
            Controls.Add(lblcourse);
            Controls.Add(lbllastname);
            Controls.Add(lblfirstname);
            Controls.Add(lblstudreg);
            Controls.Add(btnrefresh);
            Controls.Add(dgvStudents);
            Controls.Add(btnsearch);
            Controls.Add(txtSearch);
            Controls.Add(lblstudmaslist);
            Name = "StudentList";
            Text = "StudentList";
            Load += StudentList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblstudmaslist;
        private TextBox txtSearch;
        private Button btnsearch;
        private DataGridView dgvStudents;
        private Button btnrefresh;
        private Button btnsaverecord;
        private ComboBox cmbsection;
        private ComboBox cmbcourse;
        private TextBox TextBox3;
        private TextBox txtlastname;
        private TextBox txtfirstname;
        private Label lblsection;
        private Label lblcourse;
        private Label lbllastname;
        private Label lblfirstname;
        private Label lblstudreg;
        private TextBox txtid;
        private Label label2;
        private Label label3;
        private Button btndelete;
    }
}