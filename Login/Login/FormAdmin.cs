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
    public partial class FormAdmin : Form
    {
        private FormLogin log { get; set; }
        private string userId { get; set; }
        public FormAdmin(string userId, FormLogin log)
        {
            try
            {
                this.log = log;
                this.userId = userId;
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form: " + ex.Message);
            }
        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormAdminProfile fap = new FormAdminProfile(this.userId, this);
            fap.Visible = true;
        }

        private void lblTrainer_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormManageTrainer fmt = new FormManageTrainer(this.userId,this);
            fmt.Visible = true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible=false;
            FormGymManagement fgm = new FormGymManagement(this.userId, this);
            fgm.Visible = true;
        }

        private void lblSellsRecord_Click(object sender, EventArgs e)
        {
            this.Visible =false;
            FormSellRecord fsr = new FormSellRecord(this.userId, this);
            fsr.Visible = true;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();

        }
    }
}
