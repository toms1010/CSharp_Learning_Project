using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LOGIN__ADD__EDIT__DELETE_
{
    public partial class Form2 : Form
    {
        private string connectionString = "server=localhost;user=root;password=toms123;port=3306;database=login_and_register";
        private Form1 loginForm; 

        public Form2(Form1 form1)
        {
            InitializeComponent();
            this.loginForm = form1;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtB_firstName_TextChanged(object sender, EventArgs e) { }
        private void txtB_lastName_TextChanged(object sender, EventArgs e) { }
        private void txtB_userName_TextChanged(object sender, EventArgs e) { }
        private void txtB_password_TextChanged(object sender, EventArgs e) { }
        private void txtb_confirmPassword_TextChanged(object sender, EventArgs e) { }

      
        private void btn2_Click(object sender, EventArgs e)
        {
            this.Close();
            if (loginForm != null)
                loginForm.Show();
        }

  
        private void btn1_Click(object sender, EventArgs e)
        {
            string firstName = txtB_firstName.Text.Trim();
            string lastName = txtB_lastName.Text.Trim();
            string username = txtB_userName.Text.Trim();
            string password = txtB_password.Text.Trim();
            string confirmPassword = txtb_confirmPassword.Text.Trim();

           
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("All fields are required!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Password and Confirm Password do not match!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtB_password.Clear();
                txtb_confirmPassword.Clear();
                txtB_password.Focus();
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string checkUserQuery = "SELECT COUNT(*) FROM users WHERE username = @username";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkUserQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (userCount > 0)
                        {
                            MessageBox.Show("Username already exists! Choose a different one.", "Registration Failed",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtB_userName.Clear();
                            txtB_userName.Focus();
                            return;
                        }
                    }

                    string registerQuery = @"
                        INSERT INTO users (username, password, first_name, last_name) 
                        VALUES (@username, @password, @first_name, @last_name)";

                    using (MySqlCommand cmd = new MySqlCommand(registerQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@first_name", firstName);
                        cmd.Parameters.AddWithValue("@last_name", lastName);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Registration successful!\n\nFirst Name: {firstName}\nLast Name: {lastName}\nUsername: {username}\n\nYou can now login.",
                                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                          
                            txtB_firstName.Clear();
                            txtB_lastName.Clear();
                            txtB_userName.Clear();
                            txtB_password.Clear();
                            txtb_confirmPassword.Clear();

                            this.Close();
                            if (loginForm != null)
                                loginForm.Show();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"MySQL Error: {ex.Message}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}