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
    public partial class FormSellRecord : Form
    {
        private DataAccess Da { get; set; }
        private string userId { get; set; }
        private FormLogin log { get; set; }
        private FormAdmin fa {  get; set; }
        public FormSellRecord(string userId,FormAdmin fa)
        {
            InitializeComponent();
            this.userId = userId;
            this.fa = fa;
            this.Da = new DataAccess();
            this.PopulateGidView();
        }
        public void PopulateGidView(string sql = "select * from RecordTable;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvSellsRecord.AutoGenerateColumns = false;
            this.dgvSellsRecord.DataSource = ds.Tables[0];

        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormAdminProfile fap = new FormAdminProfile(this.userId, this.fa);
            fap.Visible = true;
        }

        private void lblTrainer_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormManageTrainer fmt = new FormManageTrainer(this.userId, this.fa);
            fmt.Visible = true;
        }

        private void lblGymManagement_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            FormGymManagement fgm = new FormGymManagement(this.userId, this.fa);
            fgm.Visible = true;
        }

        private void lblSellsRecord_Click(object sender, EventArgs e)
        {
            this.Visible=true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormAdmin fa = new FormAdmin(this.userId, this.log);
            fa.Visible = true;
            this.Visible = false;
        }
    }
}
