using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//step 1
using System.Data.SqlClient;
using System.Windows.Forms;
using BCrypt.Net; //use for hash password

namespace ExpensesMangementSysytem
{
    public partial class register : Form
    {
        //step2
        
        SqlConnection connect2 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True");
        public string username;
        private string password;
        private string cpassword;

        

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Cpassword
        {
            get { return cpassword; }
            set { cpassword = value; }
        }

        public register()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_loginbtn_Click(object sender, EventArgs e)
        {
            login logginform = new login();
            logginform.Show();
            this.Hide();
        }

        private void register_username_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            // Update the class variables with the current input values
            username = register_username.Text.Trim();
            Password = register_password.Text.Trim();
            Cpassword = register_cPassword.Text.Trim();

            // Validate inputs before proceeding
            try
            {
                ValidateInputs();

                if (Password != Cpassword)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }
                if (IsUsernameTaken(username))
                {
                    MessageBox.Show("Username already exists. Please choose a different username.");
                    return;
                }

                // Hash the password before storing it
                string hashedPassword = HashPassword(Password);

                // Use parameterized queries to prevent SQL injection
                //step 03
                string query = "INSERT INTO register (username, password) VALUES (@username, @password)";
                //step 04
                SqlCommand cmd = new SqlCommand(query, connect2);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", hashedPassword);
                //step 05
                connect2.Open();
                //step 06
                cmd.ExecuteNonQuery();
                MessageBox.Show($"Welcome {username}");
                login logginform = new login();//new form open
                logginform.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connect2.Close();//step 07(additional)
            }
            

        }

        private string HashPassword(string Password)
        {
            // Implement your hashing logic here
            // For example, using BCrypt:
            return BCrypt.Net.BCrypt.HashPassword(Password);
        }

        private void ValidateInputs()//validation set
        {
            
            if (string.IsNullOrEmpty(username))
            {
                throw new Exception("Username cannot be empty.");    
            }

            if (string.IsNullOrEmpty(Password))
            {
                throw new Exception("Password cannot be empty.");
            }

            if (Password.Length > 10)
            {
                throw new Exception("Password must be less than 10 characters.");
            }

            if (string.IsNullOrEmpty(Cpassword))
            {
                throw new Exception("Confirm password cannot be empty.");
            }
            
            
        }

        private void register_password_TextChanged(object sender, EventArgs e)
        {
            register_password.UseSystemPasswordChar = true;//hide password
        }

        private void register_cPassword_TextChanged(object sender, EventArgs e)
        {

           
            register_cPassword.UseSystemPasswordChar = true;//hide password

        }

        private void register_showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (register_showPass.Checked)
            {
                // Show password
                register_password.UseSystemPasswordChar = false;
                register_cPassword.UseSystemPasswordChar = false;
            }
            else
            {
                // Hide password
                register_password.UseSystemPasswordChar = true;
                register_cPassword.UseSystemPasswordChar = true;
            }
        }

        private bool IsUsernameTaken(string username)
        {
            string query = "SELECT COUNT(*) FROM register WHERE username = @username";
            using (SqlCommand cmd = new SqlCommand(query, connect2))
            {
                cmd.Parameters.AddWithValue("@username", username);
                try
                {
                    connect2.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                finally
                {
                    connect2.Close();
                }
            }
        }

    }
}
