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
    public partial class FormManageTrainer : Form
    {
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        private FormLogin log { get; set; }
        private FormAdmin fa { get; set; }
        public FormManageTrainer()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulatedGridView();
            this.AutoIdGenerate();

        }
        public FormManageTrainer(string userId, FormAdmin fa)
        {
            InitializeComponent();
            this.userId= userId;
            this.fa = fa;
            this.Da = new DataAccess();
            this.PopulatedGridView();
            this.AutoIdGenerate();

        }
        private void PopulatedGridView(string sql = "select * from InfoTable where UserId Like 'T-%'; ")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvManageTrainer.AutoGenerateColumns = false;
            this.dgvManageTrainer.DataSource = ds.Tables[0];

        }

        private void FormManageTrainer_DoubleClick(object sender, EventArgs e)
        {
            this.txtUserId.Text = this.dgvManageTrainer.CurrentRow.Cells[0].Value.ToString();
            this.txtPassword.Text = this.dgvManageTrainer.CurrentRow.Cells[2].Value.ToString();
            this.txtUserName.Text = this.dgvManageTrainer.CurrentRow.Cells[1].Value.ToString();
            this.txtEmail.Text = this.dgvManageTrainer.CurrentRow.Cells[5].Value.ToString();
            this.txtPhoneNumber.Text = this.dgvManageTrainer.CurrentRow.Cells[4].Value.ToString();
            this.txtRole.Text = this.dgvManageTrainer.CurrentRow.Cells[3].Value.ToString();
            this.dtpDob.Text = this.dgvManageTrainer.CurrentRow.Cells[6].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please Fill Up All The Empty Fields");
                    return;
                }

                var query = "select * from InfoTable WHERE UserId ='" + this.txtUserId.Text + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    var sql = @"UPDATE InfoTable
                    SET Password = '" + this.txtPassword.Text + @"',
                        UserName = '" + this.txtUserName.Text + @"',
                        Email = '" + this.txtEmail.Text + @"',
                        PhoneNumber = '" + this.txtPhoneNumber.Text + @"',
                        Role = '" + this.txtRole.Text + @"',
                        DateOfBirth = '" + this.dtpDob.Value.ToString("yyyy-MM-dd") + @"'
                    WHERE UserId = '" + this.txtUserId.Text + @"';";

                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data Updated");
                    }
                    else
                    {
                        MessageBox.Show("Data Hasn't Updated");
                    }
                }
                else
                {
                    var sql = @"INSERT INTO InfoTable (UserId, Password, UserName, Email, PhoneNumber, Role, DateOfBirth)
                    VALUES ('" + this.txtUserId.Text + @"', '" + this.txtPassword.Text + @"', '" + this.txtUserName.Text + @"', 
                            '" + this.txtEmail.Text + @"', '" + this.txtPhoneNumber.Text + @"', '" + this.txtRole.Text + @"', 
                            '" + this.dtpDob.Value.ToString("yyyy-MM-dd") + "');";

                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data Added");
                    }
                    else
                    {
                        MessageBox.Show("Data Hasn't Added");
                    }
                }

                this.PopulatedGridView();
                this.CleanAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }

        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) ||
                string.IsNullOrEmpty(this.txtUserName.Text) ||
                string.IsNullOrEmpty(this.txtPassword.Text) ||
                string.IsNullOrEmpty(this.txtEmail.Text) ||
                string.IsNullOrEmpty(this.txtPhoneNumber.Text) ||
                string.IsNullOrEmpty(this.txtRole.Text) ||
                string.IsNullOrEmpty(this.dtpDob.Text))
            {
               // MessageBox.Show("Please fill all the fields.");
                return false;
            }
            else
            {
                return true;
            }
        }
        private void CleanAll()
        {
            this.txtUserId.Clear();
            this.txtPassword.Clear();
            this.txtUserName.Clear();
            this.txtEmail.Clear();
            this.txtPhoneNumber.Clear();
            this.txtRole.Clear();
            this.dtpDob.Text = "";
            this.dgvManageTrainer.ClearSelection();
            this.AutoIdGenerate();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.CleanAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvManageTrainer.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var userId = this.dgvManageTrainer.CurrentRow.Cells["UserId"].Value.ToString();
                var name = this.dgvManageTrainer.CurrentRow.Cells["UserName"].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure you want to delete the user " + name + "?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;

                string query = "SELECT * FROM InfoTable WHERE UserId = '" + userId + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    string sql = "DELETE FROM InfoTable WHERE UserId = '" + userId + "'";
                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show(name.ToUpper() + " has been removed from the list.");
                    else
                        MessageBox.Show("Data hasn't been removed properly");
                }
                else
                {
                    MessageBox.Show("No matching record found to delete.");
                }

                this.PopulatedGridView();
                this.CleanAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred, please check: " + exc.Message);
            }

        }

        private void dgvManageTrainer_DoubleClick(object sender, EventArgs e)
        {
            this.txtUserId.Text = this.dgvManageTrainer.CurrentRow.Cells[0].Value.ToString();
            this.txtPassword.Text = this.dgvManageTrainer.CurrentRow.Cells[2].Value.ToString();
            this.txtUserName.Text = this.dgvManageTrainer.CurrentRow.Cells[1].Value.ToString();
            this.txtEmail.Text = this.dgvManageTrainer.CurrentRow.Cells[5].Value.ToString();
            this.txtPhoneNumber.Text = this.dgvManageTrainer.CurrentRow.Cells[4].Value.ToString();
            this.txtRole.Text = this.dgvManageTrainer.CurrentRow.Cells[3].Value.ToString();
            this.dtpDob.Text = this.dgvManageTrainer.CurrentRow.Cells[6].Value.ToString();
        }
        private void AutoIdGenerate()
        {

            string sql = "SELECT UserId FROM InfoTable WHERE UserId LIKE 'T-%' ORDER BY UserId DESC;";
            
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var num = Convert.ToInt32(temp[1]);
            var newId = "T-" + (++num).ToString("d3");
            this.txtUserId.Text = newId;
        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormAdminProfile fap = new FormAdminProfile(this.userId, this.fa);
            fap.Visible = true;
        }

        private void lblTrainer_Click(object sender, EventArgs e)
        {
            this.Visible=true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible = false;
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
