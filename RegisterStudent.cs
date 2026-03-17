using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gapz
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void btnsaverecord_Click(object sender, EventArgs e)
        {
            //declare inputs
            string firstname = txtfirstname.Text.Trim();
            string lastname = txtlastname.Text.Trim();
            string course = cmbcourse.SelectedItem?.ToString();
            string sec = cmbsection.SelectedItem?.ToString();
            int age;

            //validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(sec))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            //validate input age
            if (!int.TryParse(txtage.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age");
                return;
            }

            //call connection db
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = "INSERT INTO students (firstname, lastname, course, section, age)" +
                    "VALUES (@firstname, @lastname, @course, @section, @age)";

                //create command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //parameters
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", sec);
                cmd.Parameters.AddWithValue("@age", age);

                //execute command
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student added successfully!");

                //clear fields to make new after save
                txtfirstname.Clear();
                txtlastname.Clear();
                txtage.Clear();
                cmbcourse.SelectedIndex = -1;
                cmbsection.SelectedIndex = -1;

            }

            catch (Exception Ex)
            {
                MessageBox.Show("Error: " + Ex.Message);
            }

            finally
            {
                db.Close();
            }
        }
    }
}
