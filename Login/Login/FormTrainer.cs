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
    public partial class FormTrainer : Form
    {
        private FormLogin log { get; set; }
        private string userId { get; set; }
        public FormTrainer(string userId, FormLogin log)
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
            FormTrainerProfile ftp = new FormTrainerProfile(this.userId, this);
            ftp.Visible = true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible=false;
            FormTrinerGymManagement ftm = new FormTrinerGymManagement(this.userId, this);
            ftm.Visible = true;
        }

        private void lblSell_Click(object sender, EventArgs e)
        {
            this.Visible =false;
            FormSell fs = new FormSell(this.userId, this);  
            fs.Visible = true;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();
        }
    }
}
