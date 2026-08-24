namespace FlavorCrave
{
    partial class ManagerHomeForm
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
            this.lblInventoryTitle = new System.Windows.Forms.Label();
            this.dgvIngredients = new System.Windows.Forms.DataGridView();
            this.lblNewStock = new System.Windows.Forms.Label();
            this.txtNewStock = new System.Windows.Forms.TextBox();
            this.btnUpdateStock = new System.Windows.Forms.Button();

            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.dgvMenuItems = new System.Windows.Forms.DataGridView();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.btnSaveMenuItem = new System.Windows.Forms.Button();

            this.lblReportTitle = new System.Windows.Forms.Label();
            this.lblFilterMonth = new System.Windows.Forms.Label();
            this.txtFilterMonth = new System.Windows.Forms.TextBox();
            this.lblFilterYear = new System.Windows.Forms.Label();
            this.txtFilterYear = new System.Windows.Forms.TextBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.cboFilterCategory = new System.Windows.Forms.ComboBox();
            this.lblFilterChef = new System.Windows.Forms.Label();
            this.cboFilterChef = new System.Windows.Forms.ComboBox();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.dgvSalesReport = new System.Windows.Forms.DataGridView();

            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.txtProfileName = new System.Windows.Forms.TextBox();
            this.lblProfilePassword = new System.Windows.Forms.Label();
            this.txtProfilePassword = new System.Windows.Forms.TextBox();
            this.btnUpdateProfile = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).BeginInit();
            this.SuspendLayout();

            // ===================== INVENTORY SECTION =====================

            this.lblInventoryTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblInventoryTitle.Location = new System.Drawing.Point(20, 15);
            this.lblInventoryTitle.Size = new System.Drawing.Size(300, 30);
            this.lblInventoryTitle.Text = "Ingredient Inventory";

            this.dgvIngredients.Location = new System.Drawing.Point(20, 50);
            this.dgvIngredients.Size = new System.Drawing.Size(380, 180);
            this.dgvIngredients.AllowUserToAddRows = false;
            this.dgvIngredients.ReadOnly = true;
            this.dgvIngredients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIngredients.MultiSelect = false;

            this.lblNewStock.Location = new System.Drawing.Point(20, 240);
            this.lblNewStock.Size = new System.Drawing.Size(150, 20);
            this.lblNewStock.Text = "New Stock Quantity";

            this.txtNewStock.Location = new System.Drawing.Point(20, 262);
            this.txtNewStock.Size = new System.Drawing.Size(150, 25);

            this.btnUpdateStock.Location = new System.Drawing.Point(180, 260);
            this.btnUpdateStock.Size = new System.Drawing.Size(150, 30);
            this.btnUpdateStock.Text = "Update Stock";
            this.btnUpdateStock.Click += new System.EventHandler(this.btnUpdateStock_Click);

            // ===================== MENU EDITING SECTION =====================

            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.Location = new System.Drawing.Point(430, 15);
            this.lblMenuTitle.Size = new System.Drawing.Size(300, 30);
            this.lblMenuTitle.Text = "Menu & Pricing";

            this.dgvMenuItems.Location = new System.Drawing.Point(430, 50);
            this.dgvMenuItems.Size = new System.Drawing.Size(430, 180);
            this.dgvMenuItems.AllowUserToAddRows = false;
            this.dgvMenuItems.ReadOnly = true;
            this.dgvMenuItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenuItems.MultiSelect = false;
            this.dgvMenuItems.SelectionChanged += new System.EventHandler(this.dgvMenuItems_SelectionChanged);

            this.lblItemName.Location = new System.Drawing.Point(430, 240);
            this.lblItemName.Size = new System.Drawing.Size(100, 20);
            this.lblItemName.Text = "Item Name";

            this.txtItemName.Location = new System.Drawing.Point(430, 262);
            this.txtItemName.Size = new System.Drawing.Size(130, 25);

            this.lblCategory.Location = new System.Drawing.Point(570, 240);
            this.lblCategory.Size = new System.Drawing.Size(90, 20);
            this.lblCategory.Text = "Category";

            this.cboCategory.Location = new System.Drawing.Point(570, 262);
            this.cboCategory.Size = new System.Drawing.Size(120, 25);
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Items.AddRange(new object[] { "Breakfast", "Lunch", "Dinner", "Snacks", "Drinks" });

            this.lblPrice.Location = new System.Drawing.Point(700, 240);
            this.lblPrice.Size = new System.Drawing.Size(80, 20);
            this.lblPrice.Text = "Price (RM)";

            this.txtPrice.Location = new System.Drawing.Point(700, 262);
            this.txtPrice.Size = new System.Drawing.Size(80, 25);

            this.chkAvailable.Location = new System.Drawing.Point(430, 295);
            this.chkAvailable.Size = new System.Drawing.Size(120, 25);
            this.chkAvailable.Text = "Available";

            this.btnSaveMenuItem.Location = new System.Drawing.Point(700, 293);
            this.btnSaveMenuItem.Size = new System.Drawing.Size(160, 30);
            this.btnSaveMenuItem.Text = "Save Changes";
            this.btnSaveMenuItem.Click += new System.EventHandler(this.btnSaveMenuItem_Click);

            // ===================== SALES REPORT SECTION =====================

            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.Location = new System.Drawing.Point(20, 340);
            this.lblReportTitle.Size = new System.Drawing.Size(300, 30);
            this.lblReportTitle.Text = "Sales Report";

            this.lblFilterMonth.Location = new System.Drawing.Point(20, 375);
            this.lblFilterMonth.Size = new System.Drawing.Size(80, 20);
            this.lblFilterMonth.Text = "Month (1-12)";

            this.txtFilterMonth.Location = new System.Drawing.Point(20, 397);
            this.txtFilterMonth.Size = new System.Drawing.Size(80, 25);

            this.lblFilterYear.Location = new System.Drawing.Point(110, 375);
            this.lblFilterYear.Size = new System.Drawing.Size(80, 20);
            this.lblFilterYear.Text = "Year";

            this.txtFilterYear.Location = new System.Drawing.Point(110, 397);
            this.txtFilterYear.Size = new System.Drawing.Size(80, 25);

            this.lblFilterCategory.Location = new System.Drawing.Point(200, 375);
            this.lblFilterCategory.Size = new System.Drawing.Size(90, 20);
            this.lblFilterCategory.Text = "Category";

            this.cboFilterCategory.Location = new System.Drawing.Point(200, 397);
            this.cboFilterCategory.Size = new System.Drawing.Size(130, 25);
            this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCategory.Items.AddRange(new object[] { "Breakfast", "Lunch", "Dinner", "Snacks", "Drinks" });

            this.lblFilterChef.Location = new System.Drawing.Point(340, 375);
            this.lblFilterChef.Size = new System.Drawing.Size(90, 20);
            this.lblFilterChef.Text = "Chef";

            this.cboFilterChef.Location = new System.Drawing.Point(340, 397);
            this.cboFilterChef.Size = new System.Drawing.Size(140, 25);
            this.cboFilterChef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnRunReport.Location = new System.Drawing.Point(490, 395);
            this.btnRunReport.Size = new System.Drawing.Size(110, 30);
            this.btnRunReport.Text = "Run Report";
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);

            this.btnClearFilters.Location = new System.Drawing.Point(610, 395);
            this.btnClearFilters.Size = new System.Drawing.Size(110, 30);
            this.btnClearFilters.Text = "Clear Filters";
            this.btnClearFilters.Click += new System.EventHandler(this.btnClearFilters_Click);

            this.dgvSalesReport.Location = new System.Drawing.Point(20, 435);
            this.dgvSalesReport.Size = new System.Drawing.Size(840, 200);
            this.dgvSalesReport.AllowUserToAddRows = false;
            this.dgvSalesReport.ReadOnly = true;

            // ===================== UPDATE OWN PROFILE SECTION =====================

            this.lblProfileTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblProfileTitle.Location = new System.Drawing.Point(20, 650);
            this.lblProfileTitle.Size = new System.Drawing.Size(300, 30);
            this.lblProfileTitle.Text = "Update My Profile";

            this.lblProfileName.Location = new System.Drawing.Point(20, 685);
            this.lblProfileName.Size = new System.Drawing.Size(100, 20);
            this.lblProfileName.Text = "Full Name";

            this.txtProfileName.Location = new System.Drawing.Point(20, 707);
            this.txtProfileName.Size = new System.Drawing.Size(200, 25);

            this.lblProfilePassword.Location = new System.Drawing.Point(240, 685);
            this.lblProfilePassword.Size = new System.Drawing.Size(150, 20);
            this.lblProfilePassword.Text = "New Password (optional)";

            this.txtProfilePassword.Location = new System.Drawing.Point(240, 707);
            this.txtProfilePassword.Size = new System.Drawing.Size(200, 25);

            this.btnUpdateProfile.Location = new System.Drawing.Point(460, 705);
            this.btnUpdateProfile.Size = new System.Drawing.Size(150, 30);
            this.btnUpdateProfile.Text = "Save Profile";
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);

            // ===================== FORM =====================

            this.ClientSize = new System.Drawing.Size(880, 760);
            this.Controls.Add(this.lblInventoryTitle);
            this.Controls.Add(this.dgvIngredients);
            this.Controls.Add(this.lblNewStock);
            this.Controls.Add(this.txtNewStock);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.lblMenuTitle);
            this.Controls.Add(this.dgvMenuItems);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.chkAvailable);
            this.Controls.Add(this.btnSaveMenuItem);
            this.Controls.Add(this.lblReportTitle);
            this.Controls.Add(this.lblFilterMonth);
            this.Controls.Add(this.txtFilterMonth);
            this.Controls.Add(this.lblFilterYear);
            this.Controls.Add(this.txtFilterYear);
            this.Controls.Add(this.lblFilterCategory);
            this.Controls.Add(this.cboFilterCategory);
            this.Controls.Add(this.lblFilterChef);
            this.Controls.Add(this.cboFilterChef);
            this.Controls.Add(this.btnRunReport);
            this.Controls.Add(this.btnClearFilters);
            this.Controls.Add(this.dgvSalesReport);
            this.Controls.Add(this.lblProfileTitle);
            this.Controls.Add(this.lblProfileName);
            this.Controls.Add(this.txtProfileName);
            this.Controls.Add(this.lblProfilePassword);
            this.Controls.Add(this.txtProfilePassword);
            this.Controls.Add(this.btnUpdateProfile);
            this.Text = "Flavor Crave - Manager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblInventoryTitle;
        private System.Windows.Forms.DataGridView dgvIngredients;
        private System.Windows.Forms.Label lblNewStock;
        private System.Windows.Forms.TextBox txtNewStock;
        private System.Windows.Forms.Button btnUpdateStock;

        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.DataGridView dgvMenuItems;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Button btnSaveMenuItem;

        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.Label lblFilterMonth;
        private System.Windows.Forms.TextBox txtFilterMonth;
        private System.Windows.Forms.Label lblFilterYear;
        private System.Windows.Forms.TextBox txtFilterYear;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cboFilterCategory;
        private System.Windows.Forms.Label lblFilterChef;
        private System.Windows.Forms.ComboBox cboFilterChef;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.DataGridView dgvSalesReport;

        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.TextBox txtProfileName;
        private System.Windows.Forms.Label lblProfilePassword;
        private System.Windows.Forms.TextBox txtProfilePassword;
        private System.Windows.Forms.Button btnUpdateProfile;
    }
}