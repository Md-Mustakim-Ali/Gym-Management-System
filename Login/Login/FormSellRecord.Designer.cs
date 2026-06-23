namespace Login
{
    partial class FormSellRecord
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblSellsRecord = new System.Windows.Forms.Label();
            this.lblGymManagement = new System.Windows.Forms.Label();
            this.lblTrainer = new System.Windows.Forms.Label();
            this.lblProfile = new System.Windows.Forms.Label();
            this.dgvSellsRecord = new System.Windows.Forms.DataGridView();
            this.MemberName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MemberPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrainerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GivenAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BackAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellsRecord)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.btnBack);
            this.panel1.Controls.Add(this.lblSellsRecord);
            this.panel1.Controls.Add(this.lblGymManagement);
            this.panel1.Controls.Add(this.lblTrainer);
            this.panel1.Controls.Add(this.lblProfile);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(-6, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(185, 448);
            this.panel1.TabIndex = 1;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Moccasin;
            this.btnBack.Location = new System.Drawing.Point(39, 359);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(95, 29);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblSellsRecord
            // 
            this.lblSellsRecord.AutoSize = true;
            this.lblSellsRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellsRecord.Location = new System.Drawing.Point(23, 265);
            this.lblSellsRecord.Name = "lblSellsRecord";
            this.lblSellsRecord.Size = new System.Drawing.Size(111, 20);
            this.lblSellsRecord.TabIndex = 3;
            this.lblSellsRecord.Text = "Sells Record";
            this.lblSellsRecord.Click += new System.EventHandler(this.lblSellsRecord_Click);
            // 
            // lblGymManagement
            // 
            this.lblGymManagement.AutoSize = true;
            this.lblGymManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGymManagement.Location = new System.Drawing.Point(14, 188);
            this.lblGymManagement.Name = "lblGymManagement";
            this.lblGymManagement.Size = new System.Drawing.Size(149, 20);
            this.lblGymManagement.TabIndex = 2;
            this.lblGymManagement.Text = "GymManagement";
            this.lblGymManagement.Click += new System.EventHandler(this.lblGymManagement_Click);
            // 
            // lblTrainer
            // 
            this.lblTrainer.AutoSize = true;
            this.lblTrainer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrainer.Location = new System.Drawing.Point(49, 118);
            this.lblTrainer.Name = "lblTrainer";
            this.lblTrainer.Size = new System.Drawing.Size(65, 20);
            this.lblTrainer.TabIndex = 1;
            this.lblTrainer.Text = "Trainer";
            this.lblTrainer.Click += new System.EventHandler(this.lblTrainer_Click);
            // 
            // lblProfile
            // 
            this.lblProfile.AutoSize = true;
            this.lblProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfile.Location = new System.Drawing.Point(49, 52);
            this.lblProfile.Name = "lblProfile";
            this.lblProfile.Size = new System.Drawing.Size(60, 20);
            this.lblProfile.TabIndex = 0;
            this.lblProfile.Text = "Profile";
            this.lblProfile.Click += new System.EventHandler(this.lblProfile_Click);
            // 
            // dgvSellsRecord
            // 
            this.dgvSellsRecord.AllowUserToAddRows = false;
            this.dgvSellsRecord.AllowUserToDeleteRows = false;
            this.dgvSellsRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSellsRecord.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MemberName,
            this.MemberPhone,
            this.TrainerId,
            this.Type,
            this.TotalAmount,
            this.GivenAmount,
            this.BackAmount});
            this.dgvSellsRecord.Location = new System.Drawing.Point(176, 1);
            this.dgvSellsRecord.Name = "dgvSellsRecord";
            this.dgvSellsRecord.ReadOnly = true;
            this.dgvSellsRecord.Size = new System.Drawing.Size(623, 448);
            this.dgvSellsRecord.TabIndex = 2;
            // 
            // MemberName
            // 
            this.MemberName.DataPropertyName = "MemberName";
            this.MemberName.HeaderText = "Member Name";
            this.MemberName.Name = "MemberName";
            this.MemberName.ReadOnly = true;
            // 
            // MemberPhone
            // 
            this.MemberPhone.DataPropertyName = "MemberPhoneNumber";
            this.MemberPhone.HeaderText = "Member Phone Number";
            this.MemberPhone.Name = "MemberPhone";
            this.MemberPhone.ReadOnly = true;
            // 
            // TrainerId
            // 
            this.TrainerId.DataPropertyName = "TrainerId";
            this.TrainerId.HeaderText = "Trainer Id";
            this.TrainerId.Name = "TrainerId";
            this.TrainerId.ReadOnly = true;
            // 
            // Type
            // 
            this.Type.DataPropertyName = "Type";
            this.Type.HeaderText = "Type";
            this.Type.Name = "Type";
            this.Type.ReadOnly = true;
            // 
            // TotalAmount
            // 
            this.TotalAmount.DataPropertyName = "TotalAmount";
            this.TotalAmount.HeaderText = "Total Amount";
            this.TotalAmount.Name = "TotalAmount";
            this.TotalAmount.ReadOnly = true;
            // 
            // GivenAmount
            // 
            this.GivenAmount.DataPropertyName = "GivenAmount";
            this.GivenAmount.HeaderText = "Given Amount";
            this.GivenAmount.Name = "GivenAmount";
            this.GivenAmount.ReadOnly = true;
            // 
            // BackAmount
            // 
            this.BackAmount.DataPropertyName = "BackAmount";
            this.BackAmount.HeaderText = "Back Amount";
            this.BackAmount.Name = "BackAmount";
            this.BackAmount.ReadOnly = true;
            // 
            // FormSellRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvSellsRecord);
            this.Controls.Add(this.panel1);
            this.Name = "FormSellRecord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormSellRecord";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellsRecord)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblSellsRecord;
        private System.Windows.Forms.Label lblGymManagement;
        private System.Windows.Forms.Label lblTrainer;
        private System.Windows.Forms.Label lblProfile;
        private System.Windows.Forms.DataGridView dgvSellsRecord;
        private System.Windows.Forms.DataGridViewTextBoxColumn MemberName;
        private System.Windows.Forms.DataGridViewTextBoxColumn MemberPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrainerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn GivenAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn BackAmount;
    }
}