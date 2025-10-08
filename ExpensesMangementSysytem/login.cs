using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//ADO.net
using System.Data.SqlClient;
using System.Threading;
using BCrypt.Net; // Use for password verification


namespace ExpensesMangementSysytem
{
    public partial class login : Form
    {
        private string lpassword;
        public string lusername;
        private int loginAttempts = 0;  // Track login attempts
        private const int maxLoginAttempts = 3; // Maximum allowed attempts
        private const int waitTimeInSeconds = 30; // Wait time after exceeding attempts
        private string loggedn; // To take the name of logged user
        int userId = -1; // Variable to store user ID

        public string Lpassword
        {
            get { return lpassword; }
            set { lpassword = value; }
        }

        public string Loggedn
        {
            get { return loggedn; }
            set { loggedn = value; }
        }

        SqlConnection conn1 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True");

        public login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            register logginform = new register();
            logginform.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lpassword = password.Text.Trim();
            lusername = username.Text.Trim();

            // Validate inputs
            if (string.IsNullOrEmpty(lusername) || string.IsNullOrEmpty(Lpassword))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            // Prepare the query to get the password
            string query = "SELECT password FROM register WHERE username = @username";

            using (SqlCommand cmd = new SqlCommand(query, conn1))
            {
                cmd.Parameters.AddWithValue("@username", lusername);

                try
                {
                    conn1.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string hashedPassword = reader.GetString(0); // Retrieve hashed password

                        // Verify the entered password against the stored hashed password
                        if (BCrypt.Net.BCrypt.Verify(Lpassword, hashedPassword))
                        {
                            // Successful login
                            MessageBox.Show("Login successful!");
                            // Reset attempts
                            loginAttempts = 0;
                            Loggedn = lusername.Trim(); // Get the username

                            // Get the user ID
                            reader.Close(); // Close the previous reader before executing a new query
                            string idQuery = "SELECT Id FROM register WHERE username = @username";
                            using (SqlCommand idCmd = new SqlCommand(idQuery, conn1))
                            {
                                idCmd.Parameters.AddWithValue("@username", lusername);
                                object result = idCmd.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    userId = Convert.ToInt32(result);
                                }
                            }

                            if (userId != -1)
                            {
                                // Redirect to the main application or dashboard
                                Home expenses = new Home(Loggedn, userId);
                                expenses.ShowDialog();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("User ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            // Login failed
                            loginAttempts++;
                            MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            if (loginAttempts >= maxLoginAttempts)
                            {
                                MessageBox.Show($"Too many failed attempts. Please wait {waitTimeInSeconds} seconds.", "Login Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                button1.Enabled = false; // Disable the login button
                                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                                timer.Interval = waitTimeInSeconds * 1000; // Convert seconds to milliseconds
                                timer.Tick += (s, args) =>
                                {
                                    button1.Enabled = true; // Re-enable the button
                                    timer.Stop(); // Stop the timer
                                };
                                timer.Start();
                            }
                        }
                    }
                    else
                    {
                        // User not found
                        MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn1.Close();
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            password.UseSystemPasswordChar = !checkBox1.Checked; // Show/hide password based on checkbox state
        }

        private void password_TextChanged(object sender, EventArgs e)
        {
            password.UseSystemPasswordChar = true; // Ensure password is hidden
        }
    }
}
