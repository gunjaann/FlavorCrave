using FlavorCrave.Models;
using System;
using System.Windows.Forms;

namespace FlavorCrave
{
    public partial class AdminHomeForm : Form
    {
        private Admin currentAdmin;

        public AdminHomeForm(Admin admin)
        {
            InitializeComponent();
            currentAdmin = admin;
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = Admin.GetAllUsers();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            // If we're editing an existing user, save changes instead of adding a new one
            if (editingUserId != 0)
            {
                string editedFullName = txtNewFullName.Text.Trim();
                string editedPassword = txtNewPassword.Text.Trim();

                if (string.IsNullOrEmpty(editedFullName))
                {
                    MessageBox.Show("Full name cannot be empty.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // If password field was left blank, keep the existing password unchanged
                if (string.IsNullOrEmpty(editedPassword))
                {
                    string currentPasswordQuery = "SELECT Password FROM Users WHERE UserId = @UserId";
                    var currentPasswordParams = new[] { new System.Data.SqlClient.SqlParameter("@UserId", editingUserId) };
                    var result = DatabaseHelper.ExecuteQuery(currentPasswordQuery, currentPasswordParams);
                    editedPassword = result.Rows[0]["Password"].ToString();
                }

                btnSaveEdit(editedFullName, editedPassword);
                return;
            }

            // Otherwise, add a brand new user (original behaviour)
            string loginId = txtNewLoginId.Text.Trim();
            string password = txtNewPassword.Text.Trim();
            string fullName = txtNewFullName.Text.Trim();
            string role = cboRole.SelectedItem?.ToString();

            // Validation
            if (string.IsNullOrEmpty(loginId) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please select a role.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Admin.LoginIdExists(loginId))
            {
                MessageBox.Show("That Login ID is already taken. Please choose another.", "Duplicate Login ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = currentAdmin.AddUser(loginId, password, fullName, role);

            if (success)
            {
                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
            string loginId = dgvUsers.SelectedRows[0].Cells["LoginId"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to remove user '{loginId}'? This cannot be undone.",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool success = currentAdmin.RemoveUser(userId);

                if (success)
                {
                    MessageBox.Show("User removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private int editingUserId = 0; // 0 means we're adding a new user, not editing

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            editingUserId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
            txtNewLoginId.Text = dgvUsers.SelectedRows[0].Cells["LoginId"].Value.ToString();
            txtNewFullName.Text = dgvUsers.SelectedRows[0].Cells["FullName"].Value.ToString();
            txtNewPassword.Text = "";                                   

            btnAddUser.Text = "Save Changes";
            MessageBox.Show("Editing user: " + txtNewLoginId.Text + "\n\nUpdate the Full Name and/or Password fields, then click Save Changes.", "Edit Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSaveEdit(string newFullName, string newPassword)
        {
            bool success = currentAdmin.UpdateAnyUserProfile(editingUserId, newFullName, newPassword);

            if (success)
            {
                MessageBox.Show("User profile updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            editingUserId = 0;
            txtNewLoginId.Clear();
            txtNewPassword.Clear();
            txtNewFullName.Clear();
            cboRole.SelectedIndex = -1;
            btnAddUser.Text = "Add User";
        }

        private void btnMapIngredients_Click(object sender, EventArgs e)
        {
            MapIngredientForm mapForm = new MapIngredientForm(currentAdmin);
            mapForm.Show();
        }
    }
}