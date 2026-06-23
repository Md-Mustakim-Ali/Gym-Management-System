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
    public partial class FormGymManagement : Form
    {
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        private FormLogin log { get; set; }
        private FormAdmin fa { get; set; }
        public FormGymManagement()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulatedGridView();
            this.AutoIdGenerate();
            
        }
        public FormGymManagement(string userId, FormAdmin fa)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.fa = fa;
            this.userId = userId;
            this.PopulatedGridView();
            this.AutoIdGenerate();
            
        }
        private void PopulatedGridView(string sql = "Select * from GymmTable")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvGymManagement.AutoGenerateColumns = false;
            this.dgvGymManagement.DataSource = ds.Tables[0];
        }
        private void CleanAll()
        {
            this.txtGymId.Clear();
            this.txtType.Clear();
            this.txtSeat.Clear();
            this.txtFacilities.Clear();
            this.txtGymTime.Clear();
            this.txtAmount.Clear();
            this.cmbDuration.SelectedIndex = -1;
            this.dgvGymManagement.ClearSelection();
            this.AutoIdGenerate();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.CleanAll();
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtGymId.Text) || string.IsNullOrEmpty(this.txtType.Text) ||
                string.IsNullOrEmpty(this.txtSeat.Text) || string.IsNullOrEmpty(this.txtFacilities.Text) ||
                string.IsNullOrEmpty(this.txtGymTime.Text) || string.IsNullOrEmpty(this.txtAmount.Text) ||
                string.IsNullOrEmpty(this.cmbDuration.Text))

                return false;
            else
                return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                
                    if (!this.IsValidToSave())
                    {
                        MessageBox.Show("Please fill all the empty fields");
                        return;
                    }

                    string query = "SELECT * FROM GymmTable WHERE GymId = '" + this.txtGymId.Text + "'";
                    DataTable dt = this.Da.ExecuteQueryTable(query);

                    if (dt.Rows.Count == 1)
                    {
                        string sql = @"UPDATE GymmTable
           SET Type = '" + this.txtType.Text + @"', 
               Quantity = " + this.txtSeat.Text + @", 
               Facilities = '" + this.txtFacilities.Text + @"', 
               GymTime = '" + this.txtGymTime.Text + @"', 
               Price = " + this.txtAmount.Text + @", 
               Duration = '" + this.cmbDuration.Text + @"',
               OpeningTime = '" + this.txtOpeningTime.Text + @"', 
               ClosingTime = '" + this.txtClosingTime.Text + @"'
           WHERE GymId = '" + this.txtGymId.Text + "'";

                        int count = this.Da.ExecuteDMLQuery(sql);

                        if (count == 1)
                            MessageBox.Show("Data has been updated properly");
                        else
                            MessageBox.Show("Data hasn't been updated properly");
                    }
                    else
                    {
                        string sql = @"INSERT INTO GymmTable (GymId, Type, Quantity, Facilities, GymTime, Price, Duration, OpeningTime, ClosingTime)
           VALUES ('" + this.txtGymId.Text + "', '" + this.txtType.Text + "', "
                                                        + this.txtSeat.Text + ", '" + this.txtFacilities.Text + "', '"
                                                        + this.txtGymTime.Text + "', " + this.txtAmount.Text + ", '"
                                                        + this.cmbDuration.Text + "', '" + this.txtOpeningTime.Text + "', '"
                                                        + this.txtClosingTime.Text + "')";

                        int count = this.Da.ExecuteDMLQuery(sql);

                        if (count == 1)
                        {
                            MessageBox.Show("Data has been added properly.");
                            this.PopulatedGridView();
                            this.CleanAll();
                        }
                        else
                        {
                            MessageBox.Show("Data hasn't been added properly.");
                        }
                    }

                    this.PopulatedGridView();
                    this.CleanAll();
                }
                catch (Exception exc)
                {
                    MessageBox.Show("An error has occurred, please check: " + exc.Message);
                }
;
            


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvGymManagement.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var id = this.dgvGymManagement.CurrentRow.Cells["GymId"].Value.ToString();
                var type = this.dgvGymManagement.CurrentRow.Cells["Type"].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure you want to delete the gym type " + type + "?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                string query = "SELECT * FROM GymmTable WHERE GymId = '" + id + "'";
                DataTable dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    string sql = @"DELETE FROM GymmTable WHERE GymId = '" + id + "'";
                    int count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show(type.ToUpper() + " has been removed from the list.");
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

        private void dgvGymManagement_DoubleClick(object sender, EventArgs e)
        {
            this.txtGymId.Text = this.dgvGymManagement.CurrentRow.Cells["GymId"].Value.ToString();
            this.txtType.Text = this.dgvGymManagement.CurrentRow.Cells["Type"].Value.ToString();
            this.txtSeat.Text = this.dgvGymManagement.CurrentRow.Cells["Seat"].Value.ToString();
            this.txtFacilities.Text = this.dgvGymManagement.CurrentRow.Cells["Facilities"].Value.ToString();
            this.txtGymTime.Text = this.dgvGymManagement.CurrentRow.Cells["GymTime"].Value.ToString();
            this.txtAmount.Text = this.dgvGymManagement.CurrentRow.Cells["Amount"].Value.ToString();
            this.cmbDuration.Text = this.dgvGymManagement.CurrentRow.Cells["Duration"].Value.ToString();
            this.txtOpeningTime.Text = this.dgvGymManagement.CurrentRow.Cells["OpeningTime"].Value.ToString();
            this.txtClosingTime.Text = this.dgvGymManagement.CurrentRow.Cells["ClosingTime"].Value.ToString();

        }
        private void AutoIdGenerate()
        {


            string sql = "SELECT GymId from GymmTable order by GymId desc;";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var num = Convert.ToInt32(temp[1]);
            var newId = "G-" + (++num).ToString("d3");
            this.txtGymId.Text = newId;
        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormAdminProfile fap = new FormAdminProfile(this.userId, this.fa);
            fap.Visible = true;
        }

        private void lblTrainer_Click(object sender, EventArgs e)
        {
            this.Visible=false;
            FormManageTrainer fmt = new FormManageTrainer(this.userId,this.fa);
            fmt.Visible = true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible=true;
        }

        private void lblSellsRecord_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormSellRecord fsr = new FormSellRecord(this.userId, this.fa);
            fsr.Visible = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            
            FormAdmin fa = new FormAdmin(this.userId,this.log);
            fa.Visible = true;
            this.Visible = false;
        }
    }
    }

