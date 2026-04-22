namespace WindowsFormsApp1
{
    partial class TransfersForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cboPlayer = new System.Windows.Forms.ComboBox();
            this.txtFromClub = new System.Windows.Forms.TextBox();
            this.cboToClub = new System.Windows.Forms.ComboBox();
            this.dtpTransferDate = new System.Windows.Forms.DateTimePicker();
            this.numFee = new System.Windows.Forms.NumericUpDown();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.dgvTransfers = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransfers)).BeginInit();
            this.SuspendLayout();
            // 
            // cboPlayer
            // 
            this.cboPlayer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlayer.FormattingEnabled = true;
            this.cboPlayer.Location = new System.Drawing.Point(120, 17);
            this.cboPlayer.Name = "cboPlayer";
            this.cboPlayer.Size = new System.Drawing.Size(200, 21);
            this.cboPlayer.TabIndex = 10;
            this.cboPlayer.SelectedIndexChanged += new System.EventHandler(this.cboPlayer_SelectedIndexChanged);
            // 
            // txtFromClub
            // 
            this.txtFromClub.Location = new System.Drawing.Point(120, 60);
            this.txtFromClub.Name = "txtFromClub";
            this.txtFromClub.ReadOnly = true;
            this.txtFromClub.Size = new System.Drawing.Size(200, 20);
            this.txtFromClub.TabIndex = 8;
            // 
            // cboToClub
            // 
            this.cboToClub.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboToClub.FormattingEnabled = true;
            this.cboToClub.Location = new System.Drawing.Point(120, 97);
            this.cboToClub.Name = "cboToClub";
            this.cboToClub.Size = new System.Drawing.Size(200, 21);
            this.cboToClub.TabIndex = 6;
            // 
            // dtpTransferDate
            // 
            this.dtpTransferDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTransferDate.Location = new System.Drawing.Point(120, 137);
            this.dtpTransferDate.Name = "dtpTransferDate";
            this.dtpTransferDate.Size = new System.Drawing.Size(200, 20);
            this.dtpTransferDate.TabIndex = 4;
            // 
            // numFee
            // 
            this.numFee.DecimalPlaces = 2;
            this.numFee.Location = new System.Drawing.Point(120, 177);
            this.numFee.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.numFee.Name = "numFee";
            this.numFee.Size = new System.Drawing.Size(200, 20);
            this.numFee.TabIndex = 2;
            // 
            // btnTransfer
            // 
            this.btnTransfer.BackColor = System.Drawing.Color.LightGreen;
            this.btnTransfer.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTransfer.Location = new System.Drawing.Point(120, 230);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(200, 40);
            this.btnTransfer.TabIndex = 1;
            this.btnTransfer.Text = "Осъществи Трансфер";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // dgvTransfers
            // 
            this.dgvTransfers.AllowUserToAddRows = false;
            this.dgvTransfers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransfers.Location = new System.Drawing.Point(350, 20);
            this.dgvTransfers.Name = "dgvTransfers";
            this.dgvTransfers.ReadOnly = true;
            this.dgvTransfers.Size = new System.Drawing.Size(460, 400);
            this.dgvTransfers.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Избери играч:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Текущ клуб:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Нов клуб:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Дата:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 180);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Сума (Fee):";
            // 
            // TransfersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 461);
            this.Controls.Add(this.dgvTransfers);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.numFee);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtpTransferDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboToClub);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtFromClub);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboPlayer);
            this.Controls.Add(this.label1);
            this.Name = "TransfersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление на трансфери";
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransfers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboPlayer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFromClub;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboToClub;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTransferDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numFee;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.DataGridView dgvTransfers;
    }
}