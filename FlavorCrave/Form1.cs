using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlavorCrave
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {


        }

        private void txtLOGINID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string loginId = txtLoginId.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(loginId) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Login ID and Password.");
                return;
            }

            FlavorCrave.Models.User loggedInUser = FlavorCrave.Models.User.Login(loginId, password);

            if (loggedInUser == null)
            {
                MessageBox.Show("Invalid Login ID or Password.");
                return;
            }

            switch (loggedInUser.Role)
            {
                case "Admin":
                    AdminHomeForm adminForm = new AdminHomeForm((FlavorCrave.Models.Admin)loggedInUser);
                    adminForm.Show();
                    this.Hide();
                    break;

                case "Manager":
                    ManagerHomeForm managerForm = new ManagerHomeForm((FlavorCrave.Models.Manager)loggedInUser);
                    managerForm.Show();
                    this.Hide();
                    break;

                case "Cashier":
                    MessageBox.Show("Logged in as Cashier: " + loggedInUser.FullName);
                    break;

                case "Chef":
                    MessageBox.Show("Logged in as Chef: " + loggedInUser.FullName);
                    break;

                case "Customer":
                    MessageBox.Show("Logged in as Customer: " + loggedInUser.FullName);
                    break;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}