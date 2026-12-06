using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Assignment
{
    public partial class Regipage : Form
    {
        string ConnectionString =
            "Data Source=DESKTOP-VTPP2CO\\SQLEXPRESS;Initial Catalog=PRITOM;Integrated Security=True;TrustServerCertificate=True";
        public Regipage()
        {
            InitializeComponent();
        }

        private void RegiUserBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Regipage_Load(object sender, EventArgs e)
        {

        }

        private void RegiRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RegiUserBox.Text) ||
                string.IsNullOrWhiteSpace(RegiPassBox.Text) ||
                string.IsNullOrWhiteSpace(ConfPassBox.Text))
            {
                MessageBox.Show("Please fill in all required fields (Username, Password, and Confirm Password).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Password match check
            if (RegiPassBox.Text != ConfPassBox.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Database Insertion Logic
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = @"INSERT INTO Users (Username, Password) 
                                     VALUES (@Username, @Password)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", RegiUserBox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", RegiPassBox.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Account created successfully!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Navigate back to Login (Form1)
                        Form1 f1 = new Form1();
                        f1.Show();
                        this.Hide();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle duplicate Username errors (UNIQUE constraint)
                if (ex.Number == 2627)
                    MessageBox.Show("This Username is already registered. Please use a different Username.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}
