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

            System.Windows.Forms.Label lblClubFilter = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblPosFilter = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblNameFilter = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblFullName = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblBirthDate = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblClub = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblPosition = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblShirtNumber = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPlayers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShirtNumber)).BeginInit();
            this.SuspendLayout();

            // Labels
            lblClubFilter.AutoSize = true; lblClubFilter.Location = new System.Drawing.Point(20, 20); lblClubFilter.Text = "Клуб:";
            lblPosFilter.AutoSize = true; lblPosFilter.Location = new System.Drawing.Point(190, 20); lblPosFilter.Text = "Позиция:";
            lblNameFilter.AutoSize = true; lblNameFilter.Location = new System.Drawing.Point(340, 20); lblNameFilter.Text = "Име:";
            lblFullName.AutoSize = true; lblFullName.Location = new System.Drawing.Point(590, 60); lblFullName.Text = "Име и Фамилия:";
            lblBirthDate.AutoSize = true; lblBirthDate.Location = new System.Drawing.Point(590, 110); lblBirthDate.Text = "Дата на раждане:";
            lblClub.AutoSize = true; lblClub.Location = new System.Drawing.Point(590, 160); lblClub.Text = "Клуб:";
            lblPosition.AutoSize = true; lblPosition.Location = new System.Drawing.Point(590, 210); lblPosition.Text = "Позиция:";
            lblShirtNumber.AutoSize = true; lblShirtNumber.Location = new System.Drawing.Point(590, 260); lblShirtNumber.Text = "Номер:";

            // Filters
            this.cboClubFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboClubFilter.Location = new System.Drawing.Point(60, 17); this.cboClubFilter.Size = new System.Drawing.Size(120, 24);
            this.cboPositionFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboPositionFilter.Items.AddRange(new object[] { "Всички", "GK", "DF", "MF", "FW" }); this.cboPositionFilter.Location = new System.Drawing.Point(250, 17); this.cboPositionFilter.Size = new System.Drawing.Size(80, 24);
            this.txtSearchName.Location = new System.Drawing.Point(380, 18); this.txtSearchName.Size = new System.Drawing.Size(150, 22);
            this.btnSearch.Location = new System.Drawing.Point(540, 16); this.btnSearch.Size = new System.Drawing.Size(80, 26); this.btnSearch.Text = "Търси";

            // Grid
            this.dgvPlayers.AllowUserToAddRows = false; this.dgvPlayers.Location = new System.Drawing.Point(20, 60); this.dgvPlayers.MultiSelect = false; this.dgvPlayers.ReadOnly = true; this.dgvPlayers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvPlayers.Size = new System.Drawing.Size(550, 400);

            // Inputs
            this.txtFullName.Location = new System.Drawing.Point(590, 80); this.txtFullName.Size = new System.Drawing.Size(200, 22);
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short; this.dtpBirthDate.Location = new System.Drawing.Point(590, 130); this.dtpBirthDate.Size = new System.Drawing.Size(200, 22);
            this.cboClub.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboClub.Location = new System.Drawing.Point(590, 180); this.cboClub.Size = new System.Drawing.Size(200, 24);
            this.cboPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboPosition.Items.AddRange(new object[] { "GK", "DF", "MF", "FW" }); this.cboPosition.Location = new System.Drawing.Point(590, 230); this.cboPosition.Size = new System.Drawing.Size(200, 24);
            this.numShirtNumber.Location = new System.Drawing.Point(590, 280); this.numShirtNumber.Size = new System.Drawing.Size(80, 22);

            // Buttons
            this.btnAdd.BackColor = System.Drawing.Color.LightGreen; this.btnAdd.Location = new System.Drawing.Point(590, 330); this.btnAdd.Size = new System.Drawing.Size(90, 30); this.btnAdd.Text = "Добави";
            this.btnUpdate.BackColor = System.Drawing.Color.LightYellow; this.btnUpdate.Location = new System.Drawing.Point(700, 330); this.btnUpdate.Size = new System.Drawing.Size(90, 30); this.btnUpdate.Text = "Редактирай";
            this.btnDelete.BackColor = System.Drawing.Color.LightCoral; this.btnDelete.Location = new System.Drawing.Point(590, 370); this.btnDelete.Size = new System.Drawing.Size(90, 30); this.btnDelete.Text = "Изтрий";
            this.btnClear.Location = new System.Drawing.Point(700, 370); this.btnClear.Size = new System.Drawing.Size(90, 30); this.btnClear.Text = "Изчисти";

            // Form
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.btnClear); this.Controls.Add(this.btnDelete); this.Controls.Add(this.btnUpdate); this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.numShirtNumber); this.Controls.Add(lblShirtNumber);
            this.Controls.Add(this.cboPosition); this.Controls.Add(lblPosition);
            this.Controls.Add(this.cboClub); this.Controls.Add(lblClub);
            this.Controls.Add(this.dtpBirthDate); this.Controls.Add(lblBirthDate);
            this.Controls.Add(this.txtFullName); this.Controls.Add(lblFullName);
            this.Controls.Add(this.dgvPlayers); this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchName); this.Controls.Add(lblNameFilter);
            this.Controls.Add(this.cboPositionFilter); this.Controls.Add(lblPosFilter);
            this.Controls.Add(this.cboClubFilter); this.Controls.Add(lblClubFilter);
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
    }
}