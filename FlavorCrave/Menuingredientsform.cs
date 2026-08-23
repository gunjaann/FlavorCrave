using FlavorCrave.Models;
using System;
using System.Windows.Forms;

namespace FlavorCrave
{
    public partial class MenuIngredientForm : Form
    {
        private Admin currentAdmin;

        public MenuIngredientForm(Admin admin)
        {
            InitializeComponent();
            currentAdmin = admin;
            LoadIngredients();
            LoadMenuItems();
        }

        // ============================================
        // INGREDIENTS
        // ============================================

        private void LoadIngredients()
        {
            string query = "SELECT * FROM Ingredients";
            dgvIngredients.DataSource = DatabaseHelper.ExecuteQuery(query);
        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            string name = txtIngredientName.Text.Trim();
            string unit = txtUnit.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(unit))
            {
                MessageBox.Show("Please enter both ingredient name and unit.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text.Trim(), out decimal quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity (0 or greater).", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = currentAdmin.AddIngredient(name, unit, quantity);

            if (success)
            {
                MessageBox.Show("Ingredient added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtIngredientName.Clear();
                txtUnit.Clear();
                txtQuantity.Clear();
                LoadIngredients();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveIngredient_Click(object sender, EventArgs e)
        {
            if (dgvIngredients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an ingredient from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ingredientId = Convert.ToInt32(dgvIngredients.SelectedRows[0].Cells["IngredientId"].Value);
            string ingredientName = dgvIngredients.SelectedRows[0].Cells["IngredientName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Remove ingredient '{ingredientName}'?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool success = currentAdmin.RemoveIngredient(ingredientId);

                if (success)
                {
                    MessageBox.Show("Ingredient removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadIngredients();
                }
                else
                {
                    MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ============================================
        // MENU ITEMS
        // ============================================

        private void LoadMenuItems()
        {
            string query = "SELECT * FROM MenuItems";
            dgvMenuItems.DataSource = DatabaseHelper.ExecuteQuery(query);
        }

        private void btnAddMenuItem_Click(object sender, EventArgs e)
        {
            string itemName = txtItemName.Text.Trim();
            string category = cboCategory.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(itemName))
            {
                MessageBox.Show("Please enter a menu item name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Please select a category.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = currentAdmin.AddMenuItem(itemName, category, price);

            if (success)
            {
                MessageBox.Show("Menu item added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtItemName.Clear();
                txtPrice.Clear();
                cboCategory.SelectedIndex = -1;
                LoadMenuItems();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMenuItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a menu item from the list first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int menuItemId = Convert.ToInt32(dgvMenuItems.SelectedRows[0].Cells["MenuItemId"].Value);
            string itemName = dgvMenuItems.SelectedRows[0].Cells["ItemName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Remove menu item '{itemName}'?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool success = currentAdmin.RemoveMenuItem(menuItemId);

                if (success)
                {
                    MessageBox.Show("Menu item removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMenuItems();
                }
                else
                {
                    MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}