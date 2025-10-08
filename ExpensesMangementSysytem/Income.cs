using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//1
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using System.Drawing.Text;

namespace ExpensesMangementSysytem
{

    public partial class Income : Form
    {
        //2
        SqlConnection conn4 = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True");
        private string loggedInUser;
        private int idl;

        private string category;
        private string item;
        private float cost;
        private string description;
        private DateTime date;


        public Income(string username, int userId)
        {
            InitializeComponent();
            loggedInUser = username;
            UpdateUserStatus();
            idl = userId;
            this.Load += new System.EventHandler(this.Income_Load);
        }

        private void UpdateUserStatus()
        {
            label24.Text = loggedInUser;
        }
        public Income()
        {
            InitializeComponent();
        }

        private void Expenses_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Remainder category = new Remainder(loggedInUser, idl);
            category.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Home home = new Home(loggedInUser,idl);
            home.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Expenses expenses = new Expenses(loggedInUser,idl);
            expenses.Show();
            this.Hide();
        }

        private void status_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs first
                category = I_cat.Text.Trim();
                if (string.IsNullOrWhiteSpace(category))
                {
                    throw new Exception("Category cannot be empty.");
                }

                item = I_item.Text.Trim();
                if (string.IsNullOrWhiteSpace(item))
                {
                    throw new Exception("Item cannot be empty.");
                }

                if (string.IsNullOrWhiteSpace(I_cost.Text.Trim()))
                {
                    throw new Exception("Cost cannot be empty.");
                }

                if (!float.TryParse(I_cost.Text.Trim(), out cost))
                {
                    throw new Exception("Invalid cost format.");
                }

                description = I_desc.Text.Trim();
                if (string.IsNullOrWhiteSpace(description))
                {
                    throw new Exception("Description cannot be empty.");
                }

                if (string.IsNullOrWhiteSpace(I_date.Text.Trim()))
                {
                    throw new Exception("Date cannot be empty.");
                }

                if (!DateTime.TryParse(I_date.Text.Trim(), out date))
                {
                    throw new Exception("Invalid date format.");
                }

                // Retrieve the ID from the register table
                int registerId = GetRegisterId(loggedInUser);
                if (registerId == -1)
                {
                    throw new Exception("User ID not found in the register table.");//To hanndle the error
                }

                // Insert data into the income table//Query
                string query = "INSERT INTO income (ID, Category, Item, Cost, Descriptioni, Datei) VALUES (@ID, @Category, @Item, @Cost, @Descriptioni, @Datei)";

                using (SqlCommand cmd = new SqlCommand(query, conn4))
                {
                    cmd.Parameters.AddWithValue("@ID", registerId);//Use  parameterized queries to prevent SQL Injections
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Item", item);
                    cmd.Parameters.AddWithValue("@Cost", cost);
                    cmd.Parameters.AddWithValue("@Descriptioni", description);
                    cmd.Parameters.AddWithValue("@Datei", date);

                    try
                    {
                        conn4.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data inserted successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while inserting data: " + ex.Message);
                    }
                    finally
                    {
                        conn4.Close();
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

            using (SqlCommand cmd = new SqlCommand(query, conn4))//SQL command
            {
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    conn4.Open();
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
                    conn4.Close();
                }
            }

            return id;








        }
        private void LoadDataToDataGridView(SqlConnection connection)
        {
            // Query to select data
            string selectQuery = $"SELECT IncomeID,Category, Item, Cost, Descriptioni, Datei FROM income WHERE ID={idl}";

            try
            {
                // Create a SqlDataAdapter
                using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                {
                    // Create a DataSet
                    using (DataSet dataSet = new DataSet())
                    {
                        // Fill the DataSet with the data from the test table
                        adapter.Fill(dataSet, "income");

                        // Set the DataSource of the DataGridView to display the data
                        dataGridView1.DataSource = dataSet.Tables["income"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message);
            }
        }
        private void Income_Load(object sender, EventArgs e)//Load the grid view when the form is loading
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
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


        private void button1_Click(object sender, EventArgs e)
        {

            int incomeId;
            bool idValid = int.TryParse(idi.Text, out incomeId);

            if (idValid)
            {
                // Retrieve and trim input values
                category = I_cat.Text.Trim();
                item = I_item.Text.Trim();
                description = I_desc.Text.Trim();
                string costText = I_cost.Text.Trim();
                string dateText = I_date.Text.Trim();

                // Validate that all input fields are filled
                if (string.IsNullOrWhiteSpace(category) ||
                    string.IsNullOrWhiteSpace(item) ||
                    string.IsNullOrWhiteSpace(description) ||
                    string.IsNullOrWhiteSpace(costText) ||
                    string.IsNullOrWhiteSpace(dateText))
                {
                    MessageBox.Show("All fields must be filled out.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Exit the method if validation fails
                }

                // Validate and parse cost
                if (!float.TryParse(costText, out cost))
                {
                    MessageBox.Show("Invalid cost format. Please enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Exit the method if parsing fails
                }

                // Validate and parse date
                if (!DateTime.TryParse(dateText, out date))
                {
                    MessageBox.Show("Invalid date format. Please enter a valid date.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Exit the method if parsing fails
                }

                // Proceed with database update using the parsed values
                UpdateDatabase(incomeId);
            }
            else
            {
                // Show an error message if parsing fails
                MessageBox.Show("Invalid input. Please enter a valid integer for Income ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void UpdateDatabase(int incomeId)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";
            string updateQuery = @"
    UPDATE income 
    SET 
        Category = @Category,
        Item = @Item,
        Cost = @Cost,
        Descriptioni = @Descriptioni,
        Datei = @Datei
    WHERE 
        IncomeID = @IncomeID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    // Add parameters with their values
                    command.Parameters.AddWithValue("@Category", category);
                    command.Parameters.AddWithValue("@Item", item);
                    command.Parameters.AddWithValue("@Cost", cost);
                    command.Parameters.AddWithValue("@Descriptioni", description);
                    command.Parameters.AddWithValue("@Datei", date);
                    command.Parameters.AddWithValue("@IncomeID", incomeId);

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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)//Delete button
        {
            int incomeId;
            bool idValid = int.TryParse(idi.Text, out incomeId);

            if (idValid)
            {
                // Proceed with database delete using the parsed incomeId
                DeleteRecord(incomeId);
            }
            else
            {
                // Show an error message if parsing fails
                MessageBox.Show("Invalid input. Please enter a valid integer for Income ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRecord(int incomeId)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";
            string deleteQuery = @"
        DELETE FROM income 
        WHERE IncomeID = @IncomeID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    // Add parameter with its value
                    command.Parameters.AddWithValue("@IncomeID", incomeId);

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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            warning warn = new warning();
            warn.Show();
           
        }
    }
}

