using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class FormLogin : Form
    {
        private DataAccess Da { get; set; }
        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(this.txtUserId.Text) || String.IsNullOrEmpty(this.txtPassword.Text))
                {
                    MessageBox.Show("Please fill User Id and Password to continue");
                    return;
                }

                string sql = "select * from InfoTable where UserId = '" + this.txtUserId.Text + "' and Password = '" + this.txtPassword.Text + "';";
                var ds = Da.ExecuteQueryTable(sql);

                if (ds.Rows.Count == 1)
                {
                    var userId = ds.Rows[0]["UserId"].ToString();
                    var userRole = ds.Rows[0]["Role"].ToString();
                    MessageBox.Show("Welcome! You have successfully logged in.", "Login Successful");
                    this.Hide();

                    // Checking Role to determine the dashboard to show
                    if (userRole.Equals("Admin"))
                        new FormAdmin(userId, this).Show();
                    else if (userRole.Equals("Trainer"))
                        new FormTrainer(userId, this).Show();
                    else
                        MessageBox.Show("Role not defined for this user.", "Role Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Invalid ID or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred: " + exc.Message);
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            txtUserId.Clear();
            txtPassword.Clear();
        }
    }
}


