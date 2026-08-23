namespace FlavorCrave
{
    partial class MenuIngredientForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblIngredientsTitle = new System.Windows.Forms.Label();
            this.dgvIngredients = new System.Windows.Forms.DataGridView();
            this.lblIngredientName = new System.Windows.Forms.Label();
            this.txtIngredientName = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.btnRemoveIngredient = new System.Windows.Forms.Button();

            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.dgvMenuItems = new System.Windows.Forms.DataGridView();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnAddMenuItem = new System.Windows.Forms.Button();
            this.btnRemoveMenuItem = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).BeginInit();
            this.SuspendLayout();

            // ===================== INGREDIENTS SECTION (LEFT) =====================

            this.lblIngredientsTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblIngredientsTitle.Location = new System.Drawing.Point(20, 15);
            this.lblIngredientsTitle.Size = new System.Drawing.Size(300, 30);
            this.lblIngredientsTitle.Text = "Ingredients";

            this.dgvIngredients.Location = new System.Drawing.Point(20, 55);
            this.dgvIngredients.Size = new System.Drawing.Size(480, 220);
            this.dgvIngredients.AllowUserToAddRows = false;
            this.dgvIngredients.ReadOnly = true;
            this.dgvIngredients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIngredients.MultiSelect = false;

            this.lblIngredientName.Location = new System.Drawing.Point(20, 290);
            this.lblIngredientName.Size = new System.Drawing.Size(120, 20);
            this.lblIngredientName.Text = "Ingredient Name";

            this.txtIngredientName.Location = new System.Drawing.Point(20, 312);
            this.txtIngredientName.Size = new System.Drawing.Size(140, 25);

            this.lblUnit.Location = new System.Drawing.Point(170, 290);
            this.lblUnit.Size = new System.Drawing.Size(80, 20);
            this.lblUnit.Text = "Unit";

            this.txtUnit.Location = new System.Drawing.Point(170, 312);
            this.txtUnit.Size = new System.Drawing.Size(100, 25);

            this.lblQuantity.Location = new System.Drawing.Point(280, 290);
            this.lblQuantity.Size = new System.Drawing.Size(100, 20);
            this.lblQuantity.Text = "Quantity In Stock";

            this.txtQuantity.Location = new System.Drawing.Point(280, 312);
            this.txtQuantity.Size = new System.Drawing.Size(100, 25);

            this.btnAddIngredient.Location = new System.Drawing.Point(20, 350);
            this.btnAddIngredient.Size = new System.Drawing.Size(150, 35);
            this.btnAddIngredient.Text = "Add Ingredient";
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);

            this.btnRemoveIngredient.Location = new System.Drawing.Point(180, 350);
            this.btnRemoveIngredient.Size = new System.Drawing.Size(150, 35);
            this.btnRemoveIngredient.Text = "Remove Selected";
            this.btnRemoveIngredient.Click += new System.EventHandler(this.btnRemoveIngredient_Click);

            // ===================== MENU ITEMS SECTION (RIGHT) =====================

            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.Location = new System.Drawing.Point(540, 15);
            this.lblMenuTitle.Size = new System.Drawing.Size(300, 30);
            this.lblMenuTitle.Text = "Menu Items";

            this.dgvMenuItems.Location = new System.Drawing.Point(540, 55);
            this.dgvMenuItems.Size = new System.Drawing.Size(480, 220);
            this.dgvMenuItems.AllowUserToAddRows = false;
            this.dgvMenuItems.ReadOnly = true;
            this.dgvMenuItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenuItems.MultiSelect = false;

            this.lblItemName.Location = new System.Drawing.Point(540, 290);
            this.lblItemName.Size = new System.Drawing.Size(120, 20);
            this.lblItemName.Text = "Item Name";

            this.txtItemName.Location = new System.Drawing.Point(540, 312);
            this.txtItemName.Size = new System.Drawing.Size(150, 25);

            this.lblCategory.Location = new System.Drawing.Point(700, 290);
            this.lblCategory.Size = new System.Drawing.Size(100, 20);
            this.lblCategory.Text = "Category";

            this.cboCategory.Location = new System.Drawing.Point(700, 312);
            this.cboCategory.Size = new System.Drawing.Size(140, 25);
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Items.AddRange(new object[] { "Breakfast", "Lunch", "Dinner", "Snacks", "Drinks" });

            this.lblPrice.Location = new System.Drawing.Point(850, 290);
            this.lblPrice.Size = new System.Drawing.Size(100, 20);
            this.lblPrice.Text = "Price (RM)";

            this.txtPrice.Location = new System.Drawing.Point(850, 312);
            this.txtPrice.Size = new System.Drawing.Size(100, 25);

            this.btnAddMenuItem.Location = new System.Drawing.Point(540, 350);
            this.btnAddMenuItem.Size = new System.Drawing.Size(150, 35);
            this.btnAddMenuItem.Text = "Add Menu Item";
            this.btnAddMenuItem.Click += new System.EventHandler(this.btnAddMenuItem_Click);

            this.btnRemoveMenuItem.Location = new System.Drawing.Point(700, 350);
            this.btnRemoveMenuItem.Size = new System.Drawing.Size(150, 35);
            this.btnRemoveMenuItem.Text = "Remove Selected";
            this.btnRemoveMenuItem.Click += new System.EventHandler(this.btnRemoveMenuItem_Click);

            // ===================== FORM =====================

            this.ClientSize = new System.Drawing.Size(1060, 420);
            this.Controls.Add(this.lblIngredientsTitle);
            this.Controls.Add(this.dgvIngredients);
            this.Controls.Add(this.lblIngredientName);
            this.Controls.Add(this.txtIngredientName);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.txtUnit);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnAddIngredient);
            this.Controls.Add(this.btnRemoveIngredient);
            this.Controls.Add(this.lblMenuTitle);
            this.Controls.Add(this.dgvMenuItems);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.btnAddMenuItem);
            this.Controls.Add(this.btnRemoveMenuItem);
            this.Text = "Flavor Crave - Menu & Ingredient Management";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblIngredientsTitle;
        private System.Windows.Forms.DataGridView dgvIngredients;
        private System.Windows.Forms.Label lblIngredientName;
        private System.Windows.Forms.TextBox txtIngredientName;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnAddIngredient;
        private System.Windows.Forms.Button btnRemoveIngredient;

        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.DataGridView dgvMenuItems;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnAddMenuItem;
        private System.Windows.Forms.Button btnRemoveMenuItem;
    }
}