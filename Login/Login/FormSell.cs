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
    public partial class FormSell : Form
    {
        public double GrandPrice = 0;
        public double priceTotal = 0;
        public double Price = 0;
        public double Quantity = 0;
        public double Back = 0;
        public double BackAmount = 0;
        public double givenAmount = 0;

        private string userId { get; set; }
        private FormTrainer ft { get; set; }
        private FormLogin log { get; set; }
        private DataAccess Da { get; set; }
        public FormSell()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGidView();
            this.UserData();
        }
        public FormSell(string userId, FormTrainer ft)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.userId = userId;
            this.ft = ft;
            this.PopulateGidView();
            this.UserData();
        }
        public void PopulateGidView(string sql = "select * from GymmTable;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvGymManagement.AutoGenerateColumns = false;
            this.dgvGymManagement.DataSource = ds.Tables[0];
        }
        private void CalculatePrice(double Price, double Quantity, double givenAmount)
        {

            priceTotal = Price * Quantity;
            //BackAmount = givenAmount - priceTotal;
            BackAmount = Math.Round(givenAmount - priceTotal, 2);
         
            this.txtTotalAmount.Text = priceTotal.ToString(); 
            this.txtBackAmount.Text = BackAmount.ToString();
        }
        private bool IsValidTOAdd()
        {
            if (string.IsNullOrEmpty(this.txtGymId.Text) || string.IsNullOrEmpty(this.txtType.Text) ||
                string.IsNullOrEmpty(this.txtSeat.Text) || string.IsNullOrEmpty(this.txtFacilities.Text) ||
                string.IsNullOrEmpty(this.txtGymTime.Text) || string.IsNullOrEmpty(this.txtPrice.Text) ||
                string.IsNullOrEmpty(this.cmbDuration.Text))

                return false;
            else
                return true;
        }
        private void UserData()
        {

            try
            {
                this.userId = userId;


                string query = "SELECT * FROM InfoTable WHERE UserId = '" + this.userId + "'";

                var dt = this.Da.ExecuteQueryTable(query);

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    this.txtTrainerId.Text = row["UserId"].ToString();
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
        private void ClearAll()
        {
            this.txtGymId.Clear();
            this.txtType.Clear();
            this.txtSeat.Clear();
            this.txtFacilities.Clear();
            this.txtGymTime.Clear();
            this.txtPrice.Clear();
            this.cmbDuration.SelectedIndex = -1;
            this.dgvGymManagement.ClearSelection();
            this.txtPrice.Clear();
            this.txtGivenAmount.Clear();
            this.txtBackAmount.Clear();
            this.txtMemberName.Clear();
            this.txtMemberPhone.Clear();
            this.txtTotalAmount.Clear();
            this.txtOpeningTime.Clear();
            this.txtClosingTime.Clear();
        }
        private bool IsValid()
        {
            if (String.IsNullOrEmpty(this.txtMemberName.Text) || String.IsNullOrEmpty(this.txtMemberPhone.Text))
                return false;
            else
                return true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidTOAdd())
                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }

               
                string gymId = this.dgvGymManagement.CurrentRow.Cells["GymId"].Value.ToString();
                string gymType = this.dgvGymManagement.CurrentRow.Cells["Type"].Value.ToString();
                string gymTime = this.dgvGymManagement.CurrentRow.Cells["GymTime"].Value.ToString();
                double seat = Convert.ToDouble(this.dgvGymManagement.CurrentRow.Cells["Seat"].Value.ToString());
                double amount = Convert.ToDouble(this.dgvGymManagement.CurrentRow.Cells["Amount"].Value.ToString());

                double quantity = Convert.ToDouble(this.txtSeat.Text);
                double totalAmount = quantity * amount;
                double givenAmount = Convert.ToDouble(this.txtGivenAmount.Text);

                // this.CalculatePrice(Price, quantity, givenAmount);
                this.CalculatePrice(amount, quantity, givenAmount);
                if (quantity > seat)
                {
                    MessageBox.Show("Sorry, seats are not available in the requested quantity.");
                    return;
                }

                double finalSeats = seat - quantity;
                var updateSeatsQuery = "UPDATE GymmTable SET Quantity = " + finalSeats + " WHERE GymId = '" + gymId + "'";

                this.Da.ExecuteDMLQuery(updateSeatsQuery);
               // double givenAmount = Convert.ToDouble(this.txtGivenAmount.Text);


                double backAmount = givenAmount - totalAmount;

                if (!this.IsValid())
                {
                    MessageBox.Show("Please Fill Customer Information");
                    return;
                }
                var insertQuery = @"INSERT INTO RecordTable (MemberName, MemberPhoneNumber, TrainerId, Type, TotalAmount, GivenAmount, BackAmount) 
                    VALUES ('" + this.txtMemberName.Text + "', '" + this.txtMemberPhone.Text + "', '" + this.userId + "', '" + gymType + "', '" + totalAmount + "', '" + this.txtGivenAmount.Text + "', '" + backAmount + "')";

                int count = this.Da.ExecuteDMLQuery(insertQuery);

                if (count == 1)
                {
                    MessageBox.Show("Booking Completed\nTotal Amount: " + totalAmount + "\nMember Name: " + this.txtMemberName.Text + "\nMember Phone: " + this.txtMemberPhone.Text);
                    this.ClearAll();
                }

                this.PopulateGidView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error has occurred:\n" + ex.Message);
            }

        }

      

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void dgvGymManagement_DoubleClick_1(object sender, EventArgs e)
        {
            this.txtGymId.Text = this.dgvGymManagement.CurrentRow.Cells["GymId"].Value.ToString();
            this.txtType.Text = this.dgvGymManagement.CurrentRow.Cells["Type"].Value.ToString();
            this.txtSeat.Text = this.dgvGymManagement.CurrentRow.Cells["Seat"].Value.ToString();
            this.txtFacilities.Text = this.dgvGymManagement.CurrentRow.Cells["Facilities"].Value.ToString();
            this.txtGymTime.Text = this.dgvGymManagement.CurrentRow.Cells["GymTime"].Value.ToString();
            this.txtPrice.Text = this.dgvGymManagement.CurrentRow.Cells["Amount"].Value.ToString();
            this.cmbDuration.Text = this.dgvGymManagement.CurrentRow.Cells["Duration"].Value.ToString();
            this.txtOpeningTime.Text = this.dgvGymManagement.CurrentRow.Cells["OpeningTime"].Value.ToString();
            this.txtClosingTime.Text = this.dgvGymManagement.CurrentRow.Cells["ClosingTime"].Value.ToString();

        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormTrainerProfile ftp = new FormTrainerProfile(this.userId, this.ft);
                ftp.Visible = true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormTrinerGymManagement ftgm = new FormTrinerGymManagement(this.userId, this.ft);
            ftgm.Visible = true;
        }

        private void lblSell_Click(object sender, EventArgs e)
        {
            this.Visible=true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormTrainer ft = new FormTrainer(this.userId, this.log);
            ft.Visible = true;
            this.Visible = false;
        }
    }
}
