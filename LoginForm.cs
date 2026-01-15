using ResearchLinkApp.Forms;
using ResearchLinkApp.Models;
using ResearchLinkApp.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResearchLinkApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            DatabaseHelper db = new DatabaseHelper();
            bool isConnected = db.TestConnection();
            if (!isConnected)
            {
                // Disable login functionality or inform the user
                btnLogin.Enabled = false;
                MessageBox.Show("Cannot connect to the database. Please check your connection settings.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //Move to register form
            RegistrationForm registerForm = new RegistrationForm();
            registerForm.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Input Validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Initialize Database Helper
                DatabaseHelper db = new DatabaseHelper();

                // Retrieve User from Database
                User existingUser = db.GetUserByUsername(username);

                if (existingUser == null)
                {
                    // User not found
                    MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Extract Salt and Hashed Password from Stored Password
                byte[] storedPassword = existingUser.Password;
                byte[] salt = storedPassword.Take(16).ToArray(); // Assuming salt is first 16 bytes
                byte[] storedHash = storedPassword.Skip(16).ToArray();

                // Hash the entered password with the extracted salt
                byte[] enteredHash = HashPassword(password, salt);

                // Compare the hashed passwords
                bool isPasswordMatch = enteredHash.SequenceEqual(storedHash);

                if (isPasswordMatch)
                {
                    // Authentication successful
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Redirect based on role
                    RedirectUser(existingUser.Role, existingUser.UserID);


                    // Optionally, close the Login Form
                    this.Hide();
                }
                else
                {
                    // Password does not match
                    MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                MessageBox.Show("An error occurred during login: " + ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hashes the password with the provided salt using the same method as registration
        private byte[] HashPassword(string password, byte[] salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] combined = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();
                return sha256.ComputeHash(combined);
            }
        }

        private void RedirectUser(string role, int userId)
        {
            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("User role is not defined. Please contact support.", "Role Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            switch (role.Trim().ToLower())
            {
                case "admin":
                    // Instantiate and show the AdminDashboard
                    AdminDashboard adminDashboard = new AdminDashboard();
                    adminDashboard.Show();
                    break;

                case "author":
                    // Retrieve the AuthorID using the UserID
                    DatabaseHelper db = new DatabaseHelper();
                    Author author = db.GetAuthorByUserId(userId);

                    if (author != null)
                    {
                        // Instantiate the AuthorDashboard with the correct AuthorID
                        AuthorDashboard authorDashboard = new AuthorDashboard(author.AuthorID);
                        authorDashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Author profile not found. Please contact support.", "Profile Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "user":
                    // Retrieve the UserID using the UserID
                    DatabaseHelper dbUser = new DatabaseHelper();
                    User user = dbUser.GetUserByID(userId);

                    if (user != null)
                    {
                        // Instantiate the AuthorDashboard with the correct AuthorID
                       UserDashboard userDashboard = new UserDashboard(user.UserID);
                        userDashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("User profile not found. Please contact support.", "Profile Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                default:
                    MessageBox.Show("Unknown user role.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblForgetPassword_Click(object sender, EventArgs e)
        {
            ResetPasswordForm resetPasswordForm = new ResetPasswordForm();
            resetPasswordForm.Show();
        }
    }
}
