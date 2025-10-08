using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ExpensesMangementSysytem
{
    public partial class Home : Form
    {
        SqlConnection conn9 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True");
        private string loggedInUser;
        private int idl;

       








        public Home(string username, int userId)
        {
            InitializeComponent();
            loggedInUser = username;
            UpdateUserStatus();
            idl=userId;
            this.Load += new EventHandler(Form_Load);

        }

        //Load Event
       
        private void Form_Load(object sender, EventArgs e)
        {
            IncomeToday(); // Call method here
            IncomeYesterday();
            IncomeMonthly();
            IncomeThisYear();
            ExpensesToday();
            ExpensesYesterday();
            ExpensesThisMonth();
            ExpensesThisYear();
            TotalIncome();
            TotalExpenses();
        }




        //Income Today
        private void IncomeToday()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get today's income for the specific ID
                string query = "SELECT SUM(Cost) FROM income WHERE Datei = @date_in AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    DateTime today = DateTime.Today; // Get today's date
                    cmd.Parameters.AddWithValue("@date_in", today); // Add parameter for today's date
                    cmd.Parameters.AddWithValue("@id", idl); // Add parameter for user ID

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home1.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "RS.0.00";
                }
            }
        }

        //YesterAdy
        private void IncomeYesterday()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get yesterday's income for the specific ID
                string query = "SELECT SUM(Cost) FROM income WHERE CONVERT(DATE, Datei) = DATEADD(day, -1, CAST(GETDATE() AS DATE)) AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home2.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }

        private void IncomeMonthly()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get this month's income for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM income
            WHERE CONVERT(DATE, Datei) >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
            AND CONVERT(DATE, Datei) < DATEADD(MONTH, DATEDIFF(MONTH, -1, GETDATE()), 0)
            AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home3.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }


        //Year Income
        private void IncomeThisYear()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get this year's income for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM income
            WHERE CONVERT(DATE, Datei) >= DATEADD(YEAR, DATEDIFF(YEAR, 0, GETDATE()), 0)
            AND CONVERT(DATE, Datei) < DATEADD(YEAR, DATEDIFF(YEAR, -1, GETDATE()) + 1, 0)
            AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home4.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }



        //Today Expenses
        private void ExpensesToday()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get today's expenses for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM expenses
            WHERE CONVERT(DATE, Datei) = CONVERT(DATE, GETDATE())
            AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home5.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }

        //Yesterday Expenses
        private void ExpensesYesterday()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get yesterday's expenses for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM expenses
            WHERE CONVERT(DATE, Datei) = CONVERT(DATE, DATEADD(day, -1, GETDATE()))
            AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home6.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }

        //This month expenses
        private void ExpensesThisMonth()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get this month's expenses for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM expenses
            WHERE CONVERT(DATE, Datei) >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
            AND CONVERT(DATE, Datei) <= GETDATE()
            AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home7.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }


        //This year expenses
        private void ExpensesThisYear()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get this year's expenses for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM expenses
            WHERE CONVERT(DATE, Datei) >= DATEADD(YEAR, DATEDIFF(YEAR, 0, GETDATE()), 0)
            AND CONVERT(DATE, Datei) <= GETDATE()
            AND ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home8.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }


        //Total Income

        private void TotalIncome()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get the total income so far for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM income
            WHERE ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home9.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }


        //Total Expenses

        private void TotalExpenses()
        {
            using (SqlConnection conn = new SqlConnection(conn9.ConnectionString))
            {
                conn.Open(); // Open database connection

                // Query to get the total expenses so far for the specific ID
                string query = @"
            SELECT SUM(Cost)
            FROM expenses
            WHERE ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameter for user ID
                    cmd.Parameters.AddWithValue("@id", idl);

                    object result = cmd.ExecuteScalar(); // Execute the query

                    // Update UI with the result or show $0.00 if no data
                    home10.Text = result != DBNull.Value ?
                        Convert.ToDecimal(result).ToString("C") : "Rs.0.00";
                }
            }
        }








        private void UpdateUserStatus()
        {
            label24.Text = loggedInUser;
        }
        

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Remainder category = new Remainder(loggedInUser, idl);
            category.Show();
            this.Hide();
        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Income income = new Income(loggedInUser, idl);
            income.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Expenses expenses = new Expenses(loggedInUser, idl);
            expenses.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            ChartForm cart = new ChartForm(loggedInUser, idl);
            cart.Show();
            this.Hide();
        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            warning warn = new warning();
            warn.Show();
            

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void home_1_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }
    }
}
