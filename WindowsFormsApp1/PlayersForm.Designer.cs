namespace WindowsFormsApp1
{
    partial class PlayersForm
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
            this.dgvPlayers = new System.Windows.Forms.DataGridView();
            this.cboClubFilter = new System.Windows.Forms.ComboBox();
            this.cboPositionFilter = new System.Windows.Forms.ComboBox();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.cboClub = new System.Windows.Forms.ComboBox();
            this.cboPosition = new System.Windows.Forms.ComboBox();
            this.numShirtNumber = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblClubFilter = new System.Windows.Forms.Label();
            this.lblPosFilter = new System.Windows.Forms.Label();
            this.lblNameFilter = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.lblClub = new System.Windows.Forms.Label();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblShirtNumber = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlayers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShirtNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPlayers
            // 
            this.dgvPlayers.AllowUserToAddRows = false;
            this.dgvPlayers.Location = new System.Drawing.Point(20, 60);
            this.dgvPlayers.MultiSelect = false;
            this.dgvPlayers.Name = "dgvPlayers";
            this.dgvPlayers.ReadOnly = true;
            this.dgvPlayers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlayers.Size = new System.Drawing.Size(550, 400);
            this.dgvPlayers.TabIndex = 14;
            // 
            // cboClubFilter
            // 
            this.cboClubFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClubFilter.Location = new System.Drawing.Point(60, 17);
            this.cboClubFilter.Name = "cboClubFilter";
            this.cboClubFilter.Size = new System.Drawing.Size(120, 21);
            this.cboClubFilter.TabIndex = 20;
            this.cboClubFilter.SelectedIndexChanged += new System.EventHandler(this.cboClubFilter_SelectedIndexChanged);
            // 
            // cboPositionFilter
            // 
            this.cboPositionFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPositionFilter.Items.AddRange(new object[] {
            "Всички",
            "GK",
            "DF",
            "MF",
            "FW"});
            this.cboPositionFilter.Location = new System.Drawing.Point(250, 17);
            this.cboPositionFilter.Name = "cboPositionFilter";
            this.cboPositionFilter.Size = new System.Drawing.Size(80, 21);
            this.cboPositionFilter.TabIndex = 18;
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(380, 18);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(150, 20);
            this.txtSearchName.TabIndex = 16;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(540, 16);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 26);
            this.btnSearch.TabIndex = 15;
            this.btnSearch.Text = "Търси";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(590, 80);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(200, 20);
            this.txtFullName.TabIndex = 12;
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(590, 130);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(200, 20);
            this.dtpBirthDate.TabIndex = 10;
            // 
            // cboClub
            // 
            this.cboClub.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClub.Location = new System.Drawing.Point(590, 180);
            this.cboClub.Name = "cboClub";
            this.cboClub.Size = new System.Drawing.Size(200, 21);
            this.cboClub.TabIndex = 8;
            // 
            // cboPosition
            // 
            this.cboPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPosition.Items.AddRange(new object[] {
            "GK",
            "DF",
            "MF",
            "FW"});
            this.cboPosition.Location = new System.Drawing.Point(590, 230);
            this.cboPosition.Name = "cboPosition";
            this.cboPosition.Size = new System.Drawing.Size(200, 21);
            this.cboPosition.TabIndex = 6;
            // 
            // numShirtNumber
            // 
            this.numShirtNumber.Location = new System.Drawing.Point(590, 280);
            this.numShirtNumber.Name = "numShirtNumber";
            this.numShirtNumber.Size = new System.Drawing.Size(80, 20);
            this.numShirtNumber.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.LightGreen;
            this.btnAdd.Location = new System.Drawing.Point(590, 330);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(98, 30);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Добави";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.LightYellow;
            this.btnUpdate.Location = new System.Drawing.Point(700, 330);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(108, 30);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Редактирай";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.LightCoral;
            this.btnDelete.Location = new System.Drawing.Point(590, 370);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(98, 30);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Изтрий";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(700, 370);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(108, 30);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "Изчисти";
            // 
            // lblClubFilter
            // 
            this.lblClubFilter.AutoSize = true;
            this.lblClubFilter.Location = new System.Drawing.Point(20, 20);
            this.lblClubFilter.Name = "lblClubFilter";
            this.lblClubFilter.Size = new System.Drawing.Size(34, 13);
            this.lblClubFilter.TabIndex = 21;
            this.lblClubFilter.Text = "Клуб:";
            // 
            // lblPosFilter
            // 
            this.lblPosFilter.AutoSize = true;
            this.lblPosFilter.Location = new System.Drawing.Point(190, 20);
            this.lblPosFilter.Name = "lblPosFilter";
            this.lblPosFilter.Size = new System.Drawing.Size(54, 13);
            this.lblPosFilter.TabIndex = 19;
            this.lblPosFilter.Text = "Позиция:";
            // 
            // lblNameFilter
            // 
            this.lblNameFilter.AutoSize = true;
            this.lblNameFilter.Location = new System.Drawing.Point(340, 20);
            this.lblNameFilter.Name = "lblNameFilter";
            this.lblNameFilter.Size = new System.Drawing.Size(32, 13);
            this.lblNameFilter.TabIndex = 17;
            this.lblNameFilter.Text = "Име:";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(590, 60);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(93, 13);
            this.lblFullName.TabIndex = 13;
            this.lblFullName.Text = "Име и Фамилия:";
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new System.Drawing.Point(590, 110);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(98, 13);
            this.lblBirthDate.TabIndex = 11;
            this.lblBirthDate.Text = "Дата на раждане:";
            // 
            // lblClub
            // 
            this.lblClub.AutoSize = true;
            this.lblClub.Location = new System.Drawing.Point(590, 160);
            this.lblClub.Name = "lblClub";
            this.lblClub.Size = new System.Drawing.Size(34, 13);
            this.lblClub.TabIndex = 9;
            this.lblClub.Text = "Клуб:";
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(590, 210);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(54, 13);
            this.lblPosition.TabIndex = 7;
            this.lblPosition.Text = "Позиция:";
            // 
            // lblShirtNumber
            // 
            this.lblShirtNumber.AutoSize = true;
            this.lblShirtNumber.Location = new System.Drawing.Point(590, 260);
            this.lblShirtNumber.Name = "lblShirtNumber";
            this.lblShirtNumber.Size = new System.Drawing.Size(44, 13);
            this.lblShirtNumber.TabIndex = 5;
            this.lblShirtNumber.Text = "Номер:";
            // 
            // PlayersForm
            // 
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.numShirtNumber);
            this.Controls.Add(this.lblShirtNumber);
            this.Controls.Add(this.cboPosition);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.cboClub);
            this.Controls.Add(this.lblClub);
            this.Controls.Add(this.dtpBirthDate);
            this.Controls.Add(this.lblBirthDate);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.dgvPlayers);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchName);
            this.Controls.Add(this.lblNameFilter);
            this.Controls.Add(this.cboPositionFilter);
            this.Controls.Add(this.lblPosFilter);
            this.Controls.Add(this.cboClubFilter);
            this.Controls.Add(this.lblClubFilter);
            this.Name = "PlayersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление на играчи";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlayers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShirtNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPlayers;
        private System.Windows.Forms.ComboBox cboClubFilter;
        private System.Windows.Forms.ComboBox cboPositionFilter;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.ComboBox cboClub;
        private System.Windows.Forms.ComboBox cboPosition;
        private System.Windows.Forms.NumericUpDown numShirtNumber;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblClubFilter;
        private System.Windows.Forms.Label lblPosFilter;
        private System.Windows.Forms.Label lblNameFilter;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.Label lblClub;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblShirtNumber;
    }
}