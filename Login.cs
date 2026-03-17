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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //Get username and password from the textbox, remove extra spaces
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            //Check if username or password is empty
            if(username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; //Stop the login process/program
            }

            //Call db connection string
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); //Open database connection
                //SQL query to count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";

                //Create MYSQL command 
                MySql.Data.MySqlClient.MySqlCommand cmd = 
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //Add parameter to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //Execute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if(count == 1)
                {
                    //if 1 record found, login successful
                    MessageBox.Show("Login Successful!");
                    //Open dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    //No match found
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex) 
            {
                //Show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close(); //Close Database Connection

            }





        }
    }
}
