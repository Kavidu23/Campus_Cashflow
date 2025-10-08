using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpensesMangementSysytem
{
    public partial class Remainder : Form
    {
        //2
        SqlConnection conn6 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True");
        private string loggedInUser;
        private int idl;

        private string category;
      

        public Remainder(string username, int userId)
        {
            InitializeComponent();
            loggedInUser = username;
            UpdateUserStatus();
            idl= userId;    
            this.Load += new System.EventHandler(this.Category_Load);
        }

        private void UpdateUserStatus()
        {
            label24.Text = loggedInUser;
        }
        public Remainder()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Home home = new Home(loggedInUser,idl);
            home.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Remainder category = new Remainder(loggedInUser, idl);
            category.Show();
            this.Hide();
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

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs first
                string Categorya = Category_category.Text.Trim();
                if (string.IsNullOrWhiteSpace(Categorya))
                {
                    throw new Exception("Category cannot be empty.");
                }


                // Retrieve the ID from the register table
                int registerId = GetRegisterId(loggedInUser);
                if (registerId == -1)
                {
                    throw new Exception("User ID not found in the register table.");//To hanndle the error
                }

                // Insert data into the income table//Query
                string query = "INSERT INTO category (Id, CatType) VALUES (@ID, @Category)";

                using (SqlCommand cmd = new SqlCommand(query, conn6))
                {
                    cmd.Parameters.AddWithValue("@ID", registerId);//Use  parameterized queries to prevent SQL Injections
                    cmd.Parameters.AddWithValue("@Category", Categorya);
   

                    try
                    {
                        conn6.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data inserted successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while inserting data: " + ex.Message);
                    }
                    finally
                    {
                        conn6.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Validation error: " + ex.Message);
            }
        }

        // Method to retrieve the ID from the register table based on the username
        private int GetRegisterId(string username)
        {
            int id = -1;
            //SQL query step 03
            string query = "SELECT [Id] FROM [dbo].[register] WHERE [Username] = @Username";

            using (SqlCommand cmd = new SqlCommand(query, conn6))//SQL command
            {
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    conn6.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        id = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while retrieving user ID: " + ex.Message);
                }
                finally
                {
                    conn6.Close();
                }
            }

            return id;
        }


        private void LoadDataToDataGridView(SqlConnection connection)
        {
            // Query to select data
            string selectQuery = $"SELECT CatType,CatID FROM category WHERE ID={idl}";

            try
            {
                // Create a SqlDataAdapter
                using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                {
                    // Create a DataSet
                    using (DataSet dataSet = new DataSet())
                    {
                        // Fill the DataSet with the data from the test table
                        adapter.Fill(dataSet, "category");

                        // Set the DataSource of the DataGridView to display the data
                        dataGridView3.DataSource = dataSet.Tables["category"];
                    }

                    dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                    dataGridView3.AllowUserToResizeColumns = true;
                    dataGridView3.AllowUserToResizeRows = true;
                    dataGridView3.Dock = DockStyle.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message);
            }
        }
        private void Category_Load(object sender, EventArgs e)//Load the grid view when the form is loading
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";

            using (SqlConnection conn7 = new SqlConnection(connectionString))
            {
                try
                {
                    conn7.Open();
                    LoadDataToDataGridView(conn7);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while connecting to the database: " + ex.Message);
                }
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";

            using (SqlConnection conn4 = new SqlConnection(connectionString))
            {
                try
                {
                    conn4.Open();
                    LoadDataToDataGridView(conn4);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while connecting to the database: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            int CatId;
            bool idValid = int.TryParse(Rdi.Text, out CatId);

            if (idValid)
            {
                // Retrieve and trim input values
                category = Category_category.Text.Trim();

                // Validate that all input fields are filled
                if (string.IsNullOrWhiteSpace(category))
                {
                    MessageBox.Show("All fields must be filled out.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Exit the method if validation fails
                }

                // Proceed with database update using the parsed values
                UpdateDatabase(CatId);
            }
            else
            {
                // Show an error message if parsing fails
                MessageBox.Show("Invalid input. Please enter a valid integer for Category ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDatabase(int CatId)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";
            string updateQuery = @"
        UPDATE category
        SET 
            CatType = @Category
        WHERE 
            CatID = @CatID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    // Add parameters with their values
                    command.Parameters.AddWithValue("@Category", category);
                    command.Parameters.AddWithValue("@CatID", CatId);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        // Inform the user of the outcome
                        MessageBox.Show(rowsAffected > 0 ? "Update successful!" : "No records updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while updating data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int CategoryId;
            bool idValid = int.TryParse(Rdi.Text, out CategoryId);

            if (idValid)
            {
                // Proceed with database delete using the parsed ExpensesId
                DeleteRecord(CategoryId);
            }
            else
            {
                // Show an error message if parsing fails
                MessageBox.Show("Invalid input. Please enter a valid integer for Income ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRecord(int CategoryId)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";
            string deleteQuery = @"
        DELETE FROM category
        WHERE CatID = @CategoryId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    // Add parameter with its value
                    command.Parameters.AddWithValue("@CategoryId", CategoryId);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        // Inform the user of the outcome
                        MessageBox.Show(rowsAffected > 0 ? "Record deleted successfully!" : "No records found to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while deleting data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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
    }
    }

