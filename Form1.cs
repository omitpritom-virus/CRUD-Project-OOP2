using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Assignment
{
    public partial class Form1 : Form
    {
        string ConnectionString =
           "Data Source=DESKTOP-VTPP2CO\\SQLEXPRESS;Initial Catalog=PRITOM;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void usernamebox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {
            string username = usernamebox.Text.Trim();
            string password = Passbox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both Username and Password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Table ebong column-er naam tomar database onujayi change koro
            string query = "SELECT COUNT(*) FROM Users WHERE Username=@Username AND Password=@Password";
           
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login Successful!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Login-er por jei form open hobe (jemon HomePage / Form4)
                        HomePage home = new HomePage();
                        home.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password.",
                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error:\n" + ex.Message);
            }
        }

        private void Register_Click(object sender, EventArgs e)
        {

            Regipage registerForm = new Regipage();
            registerForm.Show();
            this.Hide();

        }
    }
}
