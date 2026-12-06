using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Assignment
{
    public partial class HomePage : Form
    {
        string ConnectionString =
            "Data Source=DESKTOP-VTPP2CO\\SQLEXPRESS;Initial Catalog=PRITOM;Integrated Security=True;TrustServerCertificate=True";

        // Search korar por je record-er Id paoa jabe, seta track korar jonno
        private int? searchedUserId = null;

        public HomePage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "SELECT UserID AS [Id], FullName AS [Name], PhoneNumber AS [Phone Number], Destination FROM Users WHERE PhoneNumber IS NOT NULL";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void Destination_Click(object sender, EventArgs e)
        {
        }

        // Id value diye search
        private void Search_Click(object sender, EventArgs e)
        {
            string searchIdText = Searchbox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchIdText))
            {
                MessageBox.Show("Please enter an Id in the Search box first.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(searchIdText, out int searchId))
            {
                MessageBox.Show("Please enter a valid numeric Id to search.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "SELECT UserID AS [Id], FullName AS [Name], PhoneNumber AS [Phone Number], Destination FROM Users WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", searchId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count > 0)
                        {
                            searchedUserId = searchId;
                            Idbox.Text = dt.Rows[0]["Id"]?.ToString() ?? "";
                            Namebox.Text = dt.Rows[0]["Name"]?.ToString() ?? "";
                            Numbox.Text = dt.Rows[0]["Phone Number"]?.ToString() ?? "";
                            Destibox.Text = dt.Rows[0]["Destination"]?.ToString() ?? "";
                        }
                        else
                        {
                            searchedUserId = null;
                            MessageBox.Show("No record found with this Id.",
                                "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadData();
        }

        private void ClearFields()
        {
            searchedUserId = null;
            Idbox.Clear();
            Namebox.Clear();
            Numbox.Clear();
            Destibox.Clear();
            Searchbox.Clear();
        }

        // Id er value user dibe
        private void Create_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Idbox.Text) ||
                string.IsNullOrWhiteSpace(Namebox.Text) ||
                string.IsNullOrWhiteSpace(Numbox.Text) ||
                string.IsNullOrWhiteSpace(Destibox.Text))
            {
                MessageBox.Show("Please fill in Id, Name, Phone Number, and Destination.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(Idbox.Text.Trim(), out int userId))
            {
                MessageBox.Show("Id must be a valid number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = @"
                            SET IDENTITY_INSERT Users ON;
                            INSERT INTO Users (UserID, FullName, PhoneNumber, Destination)
                            VALUES (@UserID, @Name, @Phone, @Destination);
                            SET IDENTITY_INSERT Users OFF;";

                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@Name", Namebox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", Numbox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Destination", Destibox.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Record created successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadData();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This Id or Phone Number already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Age Id diye search korar pori Update kaj korbe
        private void Update_Click(object sender, EventArgs e)
        {
            if (searchedUserId == null)
            {
                MessageBox.Show("Please search by Id first before updating.",
                    "Search Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Namebox.Text) ||
                string.IsNullOrWhiteSpace(Numbox.Text) ||
                string.IsNullOrWhiteSpace(Destibox.Text))
            {
                MessageBox.Show("Please fill in Name, Phone Number, and Destination.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "UPDATE Users SET FullName=@Name, PhoneNumber=@Phone, Destination=@Destination WHERE UserID=@UserID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", searchedUserId.Value);
                        cmd.Parameters.AddWithValue("@Name", Namebox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", Numbox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Destination", Destibox.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Record updated successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("No record found with this Id.",
                                "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        // Age Id diye search korar pori Delete kaj korbe
        private void Delete_Click(object sender, EventArgs e)
        {
            if (searchedUserId == null)
            {
                MessageBox.Show("Please search by Id first before deleting.",
                    "Search Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "DELETE FROM Users WHERE UserID=@UserID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", searchedUserId.Value);

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Record deleted successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("No record found with this Id.",
                                "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                if (int.TryParse(row.Cells["Id"].Value?.ToString(), out int id))
                {
                    searchedUserId = id;
                    Searchbox.Text = id.ToString();
                }
                Idbox.Text = row.Cells["Id"].Value?.ToString() ?? "";
                Namebox.Text = row.Cells["Name"].Value?.ToString() ?? "";
                Numbox.Text = row.Cells["Phone Number"].Value?.ToString() ?? "";
                Destibox.Text = row.Cells["Destination"].Value?.ToString() ?? "";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Namebox_TextChanged(object sender, EventArgs e)
        {
        }
    }
}