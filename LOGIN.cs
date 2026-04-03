using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LOGIN__ADD__EDIT__DELETE_
{
    public partial class Form1 : Form
    {
        private string connectionString = "server=localhost;user=root;password=toms123;port=3306";
        private string databaseName = "login_and_register";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDatabase();
        }

        
        private void btn1_Click(object sender, EventArgs e)
        {
            string username = txtB1.Text.Trim();
            string password = txtB2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string dbConnectionString = $"server=localhost;user=root;password=toms123;port=3306;database={databaseName}";

                using (MySqlConnection connection = new MySqlConnection(dbConnectionString))
                {
                    connection.Open();

                    string loginQuery = "SELECT * FROM users WHERE username = @username AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(loginQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                MessageBox.Show($"Login successful!\nWelcome, {username}!", "Success",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                                
                                if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    Form3 adminForm = new Form3();
                                    adminForm.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    
                                    this.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password!", "Login Failed",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btn2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }

        
        private void btn3_Click_1(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            form2.Show();
            this.Hide();
        }

        
        private void CreateDatabase()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string checkDatabaseQuery = $"SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = '{databaseName}'";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkDatabaseQuery, connection))
                    {
                        object result = checkCmd.ExecuteScalar();

                        if (result == null)
                        {
                            string createDatabaseQuery = $"CREATE DATABASE {databaseName}";
                            using (MySqlCommand createCmd = new MySqlCommand(createDatabaseQuery, connection))
                            {
                                createCmd.ExecuteNonQuery();
                                MessageBox.Show($"Database '{databaseName}' created successfully!", "Success",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                                CreateTable();
                            }
                        }
                        else
                        {
                            
                            CreateTable();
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

    
        private void CreateTable()
        {
            string dbConnectionString = $"server=localhost;user=root;password=toms123;port=3306;database={databaseName}";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(dbConnectionString))
                {
                    connection.Open();

                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS users (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            username VARCHAR(50) NOT NULL UNIQUE,
                            password VARCHAR(100) NOT NULL,
                            first_name VARCHAR(50),
                            last_name VARCHAR(50),
                            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                        )";

                    using (MySqlCommand cmd = new MySqlCommand(createTableQuery, connection))
                    {
                        cmd.ExecuteNonQuery();
                        InsertSampleUsers(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating table: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void InsertSampleUsers(MySqlConnection connection)
        {
            try
            {
                string checkDataQuery = "SELECT COUNT(*) FROM users";
                using (MySqlCommand checkCmd = new MySqlCommand(checkDataQuery, connection))
                {
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count == 0)
                    {
                        
                        string insertAdmin = "INSERT INTO users (username, password, first_name, last_name) VALUES ('admin', 'admin123', 'Admin', 'User')";
                        using (MySqlCommand adminCmd = new MySqlCommand(insertAdmin, connection))
                        {
                            adminCmd.ExecuteNonQuery();
                        }

                        
                        string[] users = {
                            "john_doe", "john123", "John", "Doe",
                            "jane_smith", "jane456", "Jane", "Smith",
                            "mike_johnson", "mike789", "Michael", "Johnson",
                            "sarah_williams", "sarah123", "Sarah", "Williams",
                            "david_brown", "david456", "David", "Brown",
                            "emily_jones", "emily789", "Emily", "Jones",
                            "chris_miller", "chris123", "Christopher", "Miller",
                            "jessica_davis", "jessica456", "Jessica", "Davis",
                            "daniel_garcia", "daniel789", "Daniel", "Garcia",
                            "ashley_rodriguez", "ashley123", "Ashley", "Rodriguez",
                            "matthew_martinez", "matthew456", "Matthew", "Martinez",
                            "amanda_hernandez", "amanda789", "Amanda", "Hernandez",
                            "joshua_lopez", "joshua123", "Joshua", "Lopez",
                            "olivia_gonzalez", "olivia456", "Olivia", "Gonzalez",
                            "andrew_wilson", "andrew789", "Andrew", "Wilson",
                            "emma_anderson", "emma123", "Emma", "Anderson",
                            "ryan_thomas", "ryan456", "Ryan", "Thomas",
                            "sofia_taylor", "sofia789", "Sofia", "Taylor",
                            "brandon_moore", "brandon123", "Brandon", "Moore",
                            "megan_jackson", "megan456", "Megan", "Jackson"
                        };

                        for (int i = 0; i < users.Length; i += 4)
                        {
                            string insertUser = $@"
                                INSERT INTO users (username, password, first_name, last_name) 
                                VALUES ('{users[i]}', '{users[i + 1]}', '{users[i + 2]}', '{users[i + 3]}')";
                            using (MySqlCommand userCmd = new MySqlCommand(insertUser, connection))
                            {
                                userCmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Sample users added!\n\nAdmin: admin / admin123\n20 realistic users also added.",
                                        "Sample Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting sample users: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void txtB1_TextChanged(object sender, EventArgs e) { }
        private void txtB2_TextChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}