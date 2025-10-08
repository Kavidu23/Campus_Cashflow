using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace ExpensesMangementSysytem
{
    public partial class ChartForm : Form
    {


        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\kavin\source\repos\ExpensesMangementSysytem\Database1.mdf;Integrated Security=True";

        private string loggedInUser;
        private int idl;

        // Constructor that accepts a username
        public ChartForm(string username, int userId)
        {
            InitializeComponent();
            loggedInUser = username;
            idl = userId;
            UpdateUserStatus();
            this.Load += ChartForm_Load;
            this.Activated += ChartForm_Activated;
        }

        // Default constructor
        public ChartForm()
        {
            InitializeComponent();
            this.Load += ChartForm_Load;
            this.Activated += ChartForm_Activated;
        }

        // Method to update the user status
        private void UpdateUserStatus()
        {
            label24.Text = loggedInUser;
        }

        // Method called when the form is loaded
        private void ChartForm_Load(object sender, EventArgs e)
        {
            LoadChartData();
        }

        // Method called when the form is activated
        private void ChartForm_Activated(object sender, EventArgs e)
        {
            UpdateUserStatus();
        }

        private DataTable GetIncomeData()
        {
            DataTable dataTable = new DataTable();
            string query = $"SELECT Datei, Cost FROM income WHERE ID={idl}";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        private DataTable GetExpensesData()
        {
            DataTable dataTable = new DataTable();
            string query = $"SELECT Datei, Cost FROM expenses WHERE ID={idl}";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        private void LoadChartData()
        {
            DataTable incomeData = GetIncomeData();
            DataTable expensesData = GetExpensesData();

            // Ensure the Chart control exists on the form
            if (chart1 == null)
            {
                chart1 = new Chart
                {
                    Dock = DockStyle.Fill // Fill the parent container
                };
                this.Controls.Add(chart1);
            }

            // Clear any existing chart areas and series
            chart1.ChartAreas.Clear();
            chart1.Series.Clear();

            ChartArea chartArea = new ChartArea
            {
                Name = "ChartArea1",
                AxisX = { Title = "Date", IntervalType = DateTimeIntervalType.Days },
                AxisY = { Title = "Cost" }
            };
            chart1.ChartAreas.Add(chartArea);

            Series incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                YValueType = ChartValueType.Double,
                Color = System.Drawing.Color.Green, // Customize colors
                BorderWidth = 3, // Increase line width
                MarkerSize = 8, // Increase marker size
                MarkerStyle = MarkerStyle.Circle // Choose an appropriate marker style
            };
            chart1.Series.Add(incomeSeries);

            Series expensesSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                YValueType = ChartValueType.Double,
                Color = System.Drawing.Color.Red, // Customize colors
                BorderWidth = 3, // Increase line width
                MarkerSize = 8, // Increase marker size
                MarkerStyle = MarkerStyle.Circle // Choose an appropriate marker style
            };
            chart1.Series.Add(expensesSeries);

            // Add data to the chart
            foreach (DataRow row in incomeData.Rows)
            {
                incomeSeries.Points.AddXY(Convert.ToDateTime(row["Datei"]), Convert.ToDouble(row["Cost"]));
            }

            foreach (DataRow row in expensesData.Rows)
            {
                expensesSeries.Points.AddXY(Convert.ToDateTime(row["Datei"]), Convert.ToDouble(row["Cost"]));
            }

           
            chart1.Width = 750; // Adjust width
            chart1.Height = 440; // Adjust height
        }


        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
       

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            Expenses expenses = new Expenses(loggedInUser,idl);
            expenses.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Income income = new Income(loggedInUser, idl);
            income.Show();  
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Remainder exmainder = new Remainder(loggedInUser, idl);
            exmainder.Show();   
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Home home = new Home(loggedInUser,idl);
            home.Show();    
            this.Hide();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void ChartForm_Load_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            warning warn = new warning();
            warn.Show();
            
        }
    }
}
