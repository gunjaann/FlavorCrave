using FlavorCrave.Models;
using System;
using System.Windows.Forms;

namespace FlavorCrave
{
    public partial class MapIngredientForm : Form
    {
        private Admin currentAdmin;

        public MapIngredientForm(Admin admin)
        {
            InitializeComponent();
            currentAdmin = admin;
            LoadDropdowns();
        }

        private void LoadDropdowns()
        {
            // Fill Menu Item dropdown
            var menuTable = DatabaseHelper.ExecuteQuery("SELECT MenuItemId, ItemName FROM MenuItems");
            cboMenuItem.Items.Clear();
            foreach (System.Data.DataRow row in menuTable.Rows)
            {
                cboMenuItem.Items.Add(new ComboItem(Convert.ToInt32(row["MenuItemId"]), row["ItemName"].ToString()));
            }
            cboMenuItem.DisplayMember = "Text";

            // Fill Ingredient dropdown
            var ingredientTable = DatabaseHelper.ExecuteQuery("SELECT IngredientId, IngredientName FROM Ingredients");
            cboIngredient.Items.Clear();
            foreach (System.Data.DataRow row in ingredientTable.Rows)
            {
                cboIngredient.Items.Add(new ComboItem(Convert.ToInt32(row["IngredientId"]), row["IngredientName"].ToString()));
            }
            cboIngredient.DisplayMember = "Text";
        }

        private void cboMenuItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadExistingMappings();
        }

        private void LoadExistingMappings()
        {
            if (cboMenuItem.SelectedItem == null)
            {
                dgvMappings.DataSource = null;
                return;
            }

            int menuItemId = ((ComboItem)cboMenuItem.SelectedItem).Id;
            dgvMappings.DataSource = Admin.GetMappingsForMenuItem(menuItemId);
        }

        private void btnSaveMapping_Click(object sender, EventArgs e)
        {
            if (cboMenuItem.SelectedItem == null)
            {
                MessageBox.Show("Please select a menu item.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboIngredient.SelectedItem == null)
            {
                MessageBox.Show("Please select an ingredient.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtQuantityRequired.Text.Trim(), out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity greater than 0.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int menuItemId = ((ComboItem)cboMenuItem.SelectedItem).Id;
            int ingredientId = ((ComboItem)cboIngredient.SelectedItem).Id;

            bool success = currentAdmin.MapIngredientToMenu(menuItemId, ingredientId, quantity);

            if (success)
            {
                MessageBox.Show("Mapping saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQuantityRequired.Clear();
                cboIngredient.SelectedIndex = -1;
                LoadExistingMappings();
            }
            else
            {
                MessageBox.Show("Something went wrong. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Small helper class so the dropdown can show a name but store an ID underneath
    public class ComboItem
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public ComboItem(int id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}