using FlavorCrave.Models;
using System;
using System.Windows.Forms;

namespace FlavorCrave
{
    public partial class ManagerHomeForm : Form
    {
        private Manager currentManager;

        public ManagerHomeForm(Manager manager)
        {
            InitializeComponent();
            currentManager = manager;
            LoadIngredients();
            LoadMenuItems();
            LoadChefDropdown();
            txtProfileName.Text = currentManager.FullName;
        }

        private void LoadChefDropdown()
        {
            string query = "SELECT UserId, FullName FROM Users WHERE Role = 'Chef'";
            var table = DatabaseHelper.ExecuteQuery(query);

            cboFilterChef.Items.Clear();
            foreach (System.Data.DataRow row in table.Rows)
            {
                cboFilterChef.Items.Add(new ComboItem(Convert.ToInt32(row["UserId"]), row["FullName"].ToString()));
            }
            cboFilterChef.DisplayMember = "Text";
        }

        // ============================================
        // INGREDIENT STOCK
        // ============================================

        private void LoadIngredients()
        {
            dgvIngredients.DataSource = Manager.GetAllIngredients();
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvIngredients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an ingredient from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtNewStock.Text.Trim(), out decimal newQuantity) || newQuantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity (0 or greater).", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ingredientId = Convert.ToInt32(dgvIngredients.SelectedRows[0].Cells["IngredientId"].Value);
            bool success = currentManager.UpdateIngredientStock(ingredientId, newQuantity);

            if (success)
            {
                MessageBox.Show("Stock updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewStock.Clear();
                LoadIngredients();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================
        // MENU EDITING
        // ============================================

        private void LoadMenuItems()
        {
            dgvMenuItems.DataSource = Manager.GetAllMenuItems();
        }

        private void dgvMenuItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenuItems.SelectedRows.Count == 0) return;

            var row = dgvMenuItems.SelectedRows[0];
            txtItemName.Text = row.Cells["ItemName"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            cboCategory.SelectedItem = row.Cells["Category"].Value.ToString();
            chkAvailable.Checked = Convert.ToBoolean(row.Cells["IsAvailable"].Value);
        }

        private void btnSaveMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMenuItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a menu item to edit first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemName = txtItemName.Text.Trim();
            string category = cboCategory.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Please fill in the item name and category.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int menuItemId = Convert.ToInt32(dgvMenuItems.SelectedRows[0].Cells["MenuItemId"].Value);
            bool success = currentManager.EditMenuItem(menuItemId, itemName, category, price, chkAvailable.Checked);

            if (success)
            {
                MessageBox.Show("Menu item updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMenuItems();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================
        // SALES REPORT
        // ============================================

        private void btnRunReport_Click(object sender, EventArgs e)
        {
            int? month = null;
            int? year = null;
            string category = null;
            int? chefId = null;

            if (!string.IsNullOrEmpty(txtFilterMonth.Text.Trim()))
            {
                if (int.TryParse(txtFilterMonth.Text.Trim(), out int m)) month = m;
            }

            if (!string.IsNullOrEmpty(txtFilterYear.Text.Trim()))
            {
                if (int.TryParse(txtFilterYear.Text.Trim(), out int y)) year = y;
            }

            if (cboFilterCategory.SelectedItem != null)
            {
                category = cboFilterCategory.SelectedItem.ToString();
            }

            if (cboFilterChef.SelectedItem != null)
            {
                chefId = ((ComboItem)cboFilterChef.SelectedItem).Id;
            }

            var report = Manager.GetSalesReport(month, year, category, chefId);
            dgvSalesReport.DataSource = report;

            if (report.Rows.Count == 0)
            {
                MessageBox.Show("No sales found matching those filters.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtFilterMonth.Clear();
            txtFilterYear.Clear();
            cboFilterCategory.SelectedIndex = -1;
            cboFilterChef.SelectedIndex = -1;
            dgvSalesReport.DataSource = Manager.GetSalesReport(null, null, null, null);
        }

        // ============================================
        // UPDATE OWN PROFILE
        // ============================================

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            string newName = txtProfileName.Text.Trim();
            string newPassword = txtProfilePassword.Text.Trim();

            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Full name cannot be empty.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If password left blank, keep the current one
            if (string.IsNullOrEmpty(newPassword))
            {
                newPassword = currentManager.Password;
            }

            bool success = currentManager.UpdateProfile(newName, newPassword);

            if (success)
            {
                MessageBox.Show("Profile updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtProfilePassword.Clear();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}