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
    public partial class FormAdminProfile : Form
    {
        private FormLogin log { get; set; }
        private FormAdmin fa { get; set; }
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        public FormAdminProfile(string userId, FormAdmin fa)
        {
            InitializeComponent();
            this.userId = userId;
            this.fa = fa;
            this.Da = new DataAccess();
            if (!string.IsNullOrEmpty(this.userId))
            {
                this.AdminData();
            }
            else
            {
                MessageBox.Show("Error: No valid user ID found.");
            }
        }
        private void AdminData()
        {
            try
            {
                this.userId = userId;

                string query = "SELECT * FROM InfoTable WHERE UserId = '" + this.userId + "'";

                var dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    this.txtUserId.Text = row["UserId"].ToString();
                    this.txtUserName.Text = row["UserName"].ToString();
                    this.txtPassword.Text = row["Password"].ToString();
                    this.txtPhoneNumber.Text = row["PhoneNumber"].ToString();
                    this.txtEmail.Text = row["Email"].ToString();
                    this.txtRole.Text = row["Role"].ToString();
                    this.dtpDob.Value = DateTime.Parse(row["DateOfBirth"].ToString());
                }
                else
                {
                    MessageBox.Show("No user data found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user data: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }
                string query = "select * from InfoTable where UserId Like 'A-%'"; 
                DataTable dt = this.Da.ExecuteQueryTable(query);

                string sql = @"Update InfoTable
                   set Password = '" + this.txtPassword.Text + @"',
                   UserName = '" + this.txtUserName.Text + @"',
                   Email = '" + this.txtEmail.Text + @"',
                   PhoneNumber = '" + this.txtPhoneNumber.Text + @"',
                   DateOfBirth = '" + this.dtpDob.Value.ToString("yyyy-MM-dd") + @"'
                   where UserId = '" + this.txtUserId.Text + @"';";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Data has been updated");
                }
                else
                {
                    MessageBox.Show("Data hasn't been updated");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) || string.IsNullOrEmpty(this.txtUserName.Text) ||
                string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtPhoneNumber.Text) ||
                string.IsNullOrEmpty(this.txtEmail.Text) || string.IsNullOrEmpty(this.dtpDob.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            this.Visible = true;
        }

        private void lblTrainer_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormManageTrainer fmt = new FormManageTrainer(this.userId, this.fa);
            fmt.Visible = true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible=false;
            FormGymManagement fgm = new FormGymManagement(this.userId, this.fa);
            fgm.Visible = true;
        }

        private void lblSellsRecord_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormSellRecord fsr = new FormSellRecord(this.userId, this.fa);
            fsr.Visible = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormAdmin fa = new FormAdmin(this.userId, this.log);
            fa.Visible = true;
            this.Visible = false;
        }
    }
}
