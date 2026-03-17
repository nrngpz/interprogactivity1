using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace gapz
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            LoadStudents();
            cmbcourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbsection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            cmbcourse.SelectedIndex = -1;
            cmbsection.SelectedIndex = -1;
        }

        private void btnsaverecord_Click(object sender, EventArgs e)
        {
            //declare inputs
            string firstname = txtfirstname.Text;
            string lastname = txtlastname.Text;
            string course = cmbcourse.SelectedItem?.ToString();
            string section = cmbsection.SelectedItem?.ToString();
            int age;
            int id;

            //validate ID
            if (!int.TryParse(txtid.Text.Trim(), out id))
            {
                MessageBox.Show("Please click record to update.");
                return;
            }

            //validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            //validate age
            if (!int.TryParse(TextBox3.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter valid age.");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = @"UPDATE students
         SET firstname = @firstname,
             lastname = @lastname, 
             course = @course, 
             section = @section,
             age = @age
         WHERE id = @id";

                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", txtid.Text);
                    cmd.Parameters.AddWithValue("@firstname", txtfirstname.Text);
                    cmd.Parameters.AddWithValue("@lastname", txtlastname.Text);
                    cmd.Parameters.AddWithValue("@course", cmbcourse.Text);
                    cmd.Parameters.AddWithValue("@section", cmbsection.Text);
                    cmd.Parameters.AddWithValue("@age", TextBox3.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record updated successfully!");

                //clear * fields
                txtid.Clear();
                txtfirstname.Clear();
                txtlastname.Clear();
                cmbcourse.SelectedIndex = -1;
                cmbsection.SelectedIndex = -1;
                TextBox3.Clear();
                LoadStudents();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            finally
            {
                db.Close();
            }


        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"SELECT id, firstname, lastname, course, section, age FROM students WHERE firstname LIKE @search OR lastname LIKE @search OR course LIKE @search OR section LIKE @search";

                //create command
                MySql.Data.MySqlClient.MySqlCommand cmd =
            new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                MySql.Data.MySqlClient.MySqlDataAdapter adapter =
            new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                DataTable table = new System.Data.DataTable();

                adapter.Fill(table);

                dgvStudents.DataSource = table;

                dgvStudents.Columns["id"].HeaderText = "Student ID";
                dgvStudents.Columns["firstname"].HeaderText = "First Name";
                dgvStudents.Columns["lastname"].HeaderText = "Last Name";
                dgvStudents.Columns["course"].HeaderText = "Course";
                dgvStudents.Columns["section"].HeaderText = "Section";
                dgvStudents.Columns["age"].HeaderText = "Age";

                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);

            }
            finally
            {
                db.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtfirstname_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbcourse_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbsection_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtid.Text = row.Cells["id"].Value.ToString();
                txtfirstname.Text = row.Cells["firstname"].Value.ToString();
                txtlastname.Text = row.Cells["lastname"].Value.ToString();
                cmbcourse.Text = row.Cells["course"].Value.ToString();
                cmbsection.Text = row.Cells["section"].Value.ToString();
                TextBox3.Text = row.Cells["age"].Value.ToString();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            int ID;
            //Validate ID
            if (!int.TryParse(txtid.Text.Trim(), out ID))
            {
                MessageBox.Show("Please select a studentlist.");
                return;

            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                return;
            }


            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "DELETE FROM students WHERE id=@id";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                   new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@id", ID);

                cmd.ExecuteNonQuery();
                cmd.Dispose();

                MessageBox.Show("Students delete successfully!");

                //Clear fields and refresh
                txtid.Clear();
                txtfirstname.Clear();
                txtlastname.Clear();
                cmbcourse.SelectedIndex = -1;
                cmbsection.SelectedIndex = -1;
                TextBox3.Clear();
                LoadStudents();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();

        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtid.Text = row.Cells["id"].Value.ToString();
                txtfirstname.Text = row.Cells["firstname"].Value.ToString();
                txtlastname.Text = row.Cells["lastname"].Value.ToString();
                cmbcourse.Text = row.Cells["course"].Value.ToString();
                cmbsection.Text = row.Cells["section"].Value.ToString();
                TextBox3.Text = row.Cells["age"].Value.ToString();
            }
        }
    }
}
