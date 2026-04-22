using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class TransfersForm : Form
    {
        public TransfersForm()
        {
            InitializeComponent();
            StyleUI();  // Извикваме нашия нов метод за модерен дизайн!
            LoadData();
        }

        // --- ТОЗИ МЕТОД ПРАВИ МАГИЯТА С ДИЗАЙНА ---
        private void StyleUI()
        {
            // 1. Общ шрифт и леко сив/модерен фон на формата
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(244, 247, 252);

            // 2. Стил на бутона - плосък (Flat), модерно зелено, без грозна рамка
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.BackColor = Color.FromArgb(40, 167, 69); // Уеб зелено
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTransfer.Cursor = Cursors.Hand; // Мишката става на ръчичка

            // 3. Стил на таблицата (DataGridView)
            dgvTransfers.BackgroundColor = Color.White;
            dgvTransfers.BorderStyle = BorderStyle.None;
            dgvTransfers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; // Само хоризонтални линии

            // Цвят при селектиране на ред
            dgvTransfers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvTransfers.DefaultCellStyle.SelectionForeColor = Color.White;

            // Скриваме излишната празна колона отляво
            dgvTransfers.RowHeadersVisible = false;

            // Оправяме заглавната част (Хедърите)
            dgvTransfers.EnableHeadersVisualStyles = false;
            dgvTransfers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTransfers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 50, 65); // Тъмно синьо-сиво
            dgvTransfers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTransfers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTransfers.ColumnHeadersHeight = 35;

            // Редуване на цветовете на редовете за по-лесно четене
            dgvTransfers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
        }

        // --- ЛОГИКАТА ОСТАВА СЪЩАТА ---

        private void LoadData()
        {
            cboToClub.DataSource = Db.GetDataTable("SELECT ClubId, Name FROM clubs");
            cboToClub.DisplayMember = "Name";
            cboToClub.ValueMember = "ClubId";

            cboPlayer.DataSource = Db.GetDataTable(@"
                SELECT p.PlayerId, p.FullName, p.ClubId, c.Name AS ClubName 
                FROM players p 
                LEFT JOIN clubs c ON p.ClubId = c.ClubId");
            cboPlayer.DisplayMember = "FullName";
            cboPlayer.ValueMember = "PlayerId";

            LoadHistory();
        }

        private void LoadHistory()
        {
            string sql = @"
                SELECT t.TransferDate AS 'Дата', p.FullName AS 'Играч', 
                       c1.Name AS 'От Клуб', c2.Name AS 'Към Клуб', t.Fee AS 'Сума'
                FROM transfers t
                JOIN players p ON t.PlayerId = p.PlayerId
                LEFT JOIN clubs c1 ON t.FromClubId = c1.ClubId
                JOIN clubs c2 ON t.ToClubId = c2.ClubId
                ORDER BY t.TransferDate DESC";
            dgvTransfers.DataSource = Db.GetDataTable(sql);
        }

        private void cboPlayer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPlayer.SelectedItem is DataRowView row)
            {
                txtFromClub.Text = row["ClubName"].ToString();
                txtFromClub.Tag = row["ClubId"];
            }
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (cboPlayer.SelectedValue == null || cboToClub.SelectedValue == null) return;

            int playerId = Convert.ToInt32(cboPlayer.SelectedValue);
            int toClubId = Convert.ToInt32(cboToClub.SelectedValue);
            int fromClubId = (txtFromClub.Tag != null && txtFromClub.Tag != DBNull.Value) ? Convert.ToInt32(txtFromClub.Tag) : 0;
            decimal fee = numFee.Value;

            if (fromClubId == toClubId)
            {
                MessageBox.Show("Грешка: Играчът вече е в този клуб!", "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.ExecuteTransfer(playerId, fromClubId, toClubId, dtpTransferDate.Value, fee, "Успешен трансфер");
                MessageBox.Show("Трансферът е записан и играчът е преместен!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Системна грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}