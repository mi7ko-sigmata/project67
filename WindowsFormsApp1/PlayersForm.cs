using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class PlayersForm : Form
    {
        private string connectionString = "Server=127.0.0.1;Port=3306;Database=football_db;Uid=root;Pwd=;";

        public PlayersForm()
        {
            InitializeComponent();

            // 1. РЪЧНО ЗАКАЧАНЕ НА СЪБИТИЯТА - Оправя неработещите бутони
            // Проверяваме имената спрямо твоя дизайнер: btnAdd, btnSearch, btnUpdate, btnClear, btnDelete
            if (btnAdd != null) btnAdd.Click += BtnAddPlayer_Click;
            if (btnSearch != null) btnSearch.Click += btnSearch_Click;
            if (btnUpdate != null) btnUpdate.Click += btnEdit_Click;
            if (btnClear != null) btnClear.Click += btnClear_Click;
            if (btnDelete != null) btnDelete.Click += btnDelete_Click;

            // Свързваме клика на таблицата, за да работи редакцията
            dgvPlayers.CellClick += dgvPlayers_CellClick;

            this.Load += new EventHandler(PlayersForm_Load);
            StyleUI();
        }

        private void PlayersForm_Load(object sender, EventArgs e)
        {
            LoadClubs();
            LoadPlayers();
        }

        // МЕТОД ИЗЧИСТИ - Оправя проблема ти с бутона "Изчисти"
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtSearchName.Clear();
            numShirtNumber.Value = 0;
            cboPosition.SelectedIndex = -1;
            cboClub.SelectedIndex = -1;
            cboClubFilter.SelectedIndex = -1;
            dtpBirthDate.Value = DateTime.Now;
            LoadPlayers(); // Показва всички записи отново
        }

        // МЕТОД ИЗТРИЙ - Оправя Foreign Key грешката
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvPlayers.CurrentRow.Cells["PlayerId"].Value);

            var result = MessageBox.Show("Сигурни ли сте? Това ще изтрие играча и неговите трансфери.", "Внимание", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        // Първо трием от трансферите, за да не гърми базата данни
                        string sqlDel = "DELETE FROM transfers WHERE PlayerId = @id; DELETE FROM players WHERE PlayerId = @id;";
                        using (MySqlCommand cmd = new MySqlCommand(sqlDel, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadPlayers();
                    btnClear_Click(null, null);
                }
                catch (Exception ex) { MessageBox.Show("Грешка при изтриване: " + ex.Message); }
            }
        }

        private void dgvPlayers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPlayers.Rows[e.RowIndex];
                txtFullName.Text = row.Cells["Име на играч"].Value?.ToString();
                cboClub.Text = row.Cells["Клуб"].Value?.ToString();
                cboPosition.Text = row.Cells["Позиция"].Value?.ToString();
                numShirtNumber.Value = Convert.ToDecimal(row.Cells["Номер"].Value);
            }
        }

        // --- БАЗОВИ ФУНКЦИИ (ЗАРЕЖДАНЕ И ТЪРСЕНЕ) ---
        private void LoadPlayers(string filter = "")
        {
            try
            {
                // Важно: Селектираме PlayerId, но го крием
                string sql = @"SELECT p.PlayerId, p.FullName AS 'Име на играч', c.Name AS 'Клуб', 
                               p.Position AS 'Позиция', p.ShirtNumber AS 'Номер'
                               FROM players p JOIN clubs c ON p.ClubId = c.ClubId " + filter;
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPlayers.DataSource = dt;
                    if (dgvPlayers.Columns.Contains("PlayerId")) dgvPlayers.Columns["PlayerId"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Грешка таблица: " + ex.Message); }
        }

        private void LoadClubs()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT ClubId, Name FROM clubs ORDER BY Name";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cboClub.DataSource = dt;
                    cboClub.DisplayMember = "Name";
                    cboClub.ValueMember = "ClubId";
                    cboClubFilter.DataSource = dt.Copy();
                    cboClubFilter.DisplayMember = "Name";
                    cboClubFilter.ValueMember = "ClubId";
                    cboClubFilter.SelectedIndex = -1;
                }
            }
            catch { }
        }

        private void BtnAddPlayer_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO players (FullName, ClubId, Position, ShirtNumber, BirthDate) VALUES (@name, @club, @pos, @num, @date)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@club", cboClub.SelectedValue);
                        cmd.Parameters.AddWithValue("@pos", cboPosition.Text);
                        cmd.Parameters.AddWithValue("@num", numShirtNumber.Value);
                        cmd.Parameters.AddWithValue("@date", dtpBirthDate.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadPlayers();
                MessageBox.Show("Играчът е добавен!");
            }
            catch (Exception ex) { MessageBox.Show("Грешка добавяне: " + ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.CurrentRow == null) return;
            int playerId = Convert.ToInt32(dgvPlayers.CurrentRow.Cells["PlayerId"].Value);
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE players SET FullName=@name, ClubId=@club, Position=@pos, ShirtNumber=@num WHERE PlayerId=@id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@club", cboClub.SelectedValue);
                        cmd.Parameters.AddWithValue("@pos", cboPosition.Text);
                        cmd.Parameters.AddWithValue("@num", numShirtNumber.Value);
                        cmd.Parameters.AddWithValue("@id", playerId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadPlayers();
                MessageBox.Show("Успешна редакция!");
            }
            catch (Exception ex) { MessageBox.Show("Грешка редакция: " + ex.Message); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filter = " WHERE 1=1 ";
            if (!string.IsNullOrEmpty(txtSearchName.Text)) filter += $" AND p.FullName LIKE '%{txtSearchName.Text}%'";
            if (cboClubFilter.SelectedValue != null && cboClubFilter.SelectedIndex != -1) filter += $" AND p.ClubId = {cboClubFilter.SelectedValue}";
            LoadPlayers(filter);
        }

        private void StyleUI()
        {
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(244, 247, 252);
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    string t = btn.Text.ToLower();
                    if (t.Contains("изтрий") || t.Contains("изчисти")) btn.BackColor = Color.FromArgb(220, 53, 69);
                    else if (t.Contains("редактирай")) btn.BackColor = Color.FromArgb(255, 193, 7);
                    else if (t.Contains("търси")) btn.BackColor = Color.FromArgb(0, 123, 255);
                    else btn.BackColor = Color.FromArgb(40, 167, 69);
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.AllowUserToAddRows = false;
                }
            }
        }
    }
}