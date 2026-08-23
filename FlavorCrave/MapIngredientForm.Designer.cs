namespace FlavorCrave
{
    partial class MapIngredientForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMenuItem = new System.Windows.Forms.Label();
            this.cboMenuItem = new System.Windows.Forms.ComboBox();
            this.lblIngredient = new System.Windows.Forms.Label();
            this.cboIngredient = new System.Windows.Forms.ComboBox();
            this.lblQuantityRequired = new System.Windows.Forms.Label();
            this.txtQuantityRequired = new System.Windows.Forms.TextBox();
            this.btnSaveMapping = new System.Windows.Forms.Button();
            this.lblExisting = new System.Windows.Forms.Label();
            this.dgvMappings = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMappings)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Size = new System.Drawing.Size(400, 35);
            this.lblTitle.Text = "Map Ingredient to Menu Item";

            this.lblMenuItem.Location = new System.Drawing.Point(20, 65);
            this.lblMenuItem.Size = new System.Drawing.Size(150, 20);
            this.lblMenuItem.Text = "Menu Item";

            this.cboMenuItem.Location = new System.Drawing.Point(20, 87);
            this.cboMenuItem.Size = new System.Drawing.Size(250, 25);
            this.cboMenuItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMenuItem.SelectedIndexChanged += new System.EventHandler(this.cboMenuItem_SelectedIndexChanged);

            this.lblIngredient.Location = new System.Drawing.Point(290, 65);
            this.lblIngredient.Size = new System.Drawing.Size(150, 20);
            this.lblIngredient.Text = "Ingredient";

            this.cboIngredient.Location = new System.Drawing.Point(290, 87);
            this.cboIngredient.Size = new System.Drawing.Size(250, 25);
            this.cboIngredient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblQuantityRequired.Location = new System.Drawing.Point(560, 65);
            this.lblQuantityRequired.Size = new System.Drawing.Size(150, 20);
            this.lblQuantityRequired.Text = "Quantity Required";

            this.txtQuantityRequired.Location = new System.Drawing.Point(560, 87);
            this.txtQuantityRequired.Size = new System.Drawing.Size(120, 25);

            this.btnSaveMapping.Location = new System.Drawing.Point(700, 85);
            this.btnSaveMapping.Size = new System.Drawing.Size(140, 30);
            this.btnSaveMapping.Text = "Save Mapping";
            this.btnSaveMapping.Click += new System.EventHandler(this.btnSaveMapping_Click);

            this.lblExisting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExisting.Location = new System.Drawing.Point(20, 135);
            this.lblExisting.Size = new System.Drawing.Size(400, 25);
            this.lblExisting.Text = "Existing mappings for selected menu item:";

            this.dgvMappings.Location = new System.Drawing.Point(20, 165);
            this.dgvMappings.Size = new System.Drawing.Size(820, 220);
            this.dgvMappings.AllowUserToAddRows = false;
            this.dgvMappings.ReadOnly = true;

            this.ClientSize = new System.Drawing.Size(860, 410);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMenuItem);
            this.Controls.Add(this.cboMenuItem);
            this.Controls.Add(this.lblIngredient);
            this.Controls.Add(this.cboIngredient);
            this.Controls.Add(this.lblQuantityRequired);
            this.Controls.Add(this.txtQuantityRequired);
            this.Controls.Add(this.btnSaveMapping);
            this.Controls.Add(this.lblExisting);
            this.Controls.Add(this.dgvMappings);
            this.Text = "Flavor Crave - Map Ingredient to Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvMappings)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMenuItem;
        private System.Windows.Forms.ComboBox cboMenuItem;
        private System.Windows.Forms.Label lblIngredient;
        private System.Windows.Forms.ComboBox cboIngredient;
        private System.Windows.Forms.Label lblQuantityRequired;
        private System.Windows.Forms.TextBox txtQuantityRequired;
        private System.Windows.Forms.Button btnSaveMapping;
        private System.Windows.Forms.Label lblExisting;
        private System.Windows.Forms.DataGridView dgvMappings;
    }
}