using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp1
{
    public partial class LeaguesForm : Form
    {
        // ФИКС: Портът е променен на 3306, за да се свърже с твоя XAMPP
        private string connectionString = "Server=127.0.0.1;Port=3306;Database=football_db;Uid=root;Pwd=;";

        // Декларираме всички контроли
        private TextBox txtName, txtSeason;
        private Button btnAddLeague, btnEditLeague, btnDeleteLeague;
        private DataGridView dgvLeagues, dgvParticipants;
        private ComboBox cboAvailableClubs;
        private Button btnAddClubToLeague, btnRemoveClubFromLeague;

        public LeaguesForm()
        {
            InitializeComponent();
            BuildUI();             // Изчертава дизайна
            StyleUI();             // Прилага цветовете и стила

            this.Load += LeaguesForm_Load;
            dgvLeagues.SelectionChanged += DgvLeagues_SelectionChanged;
        }

        private void BuildUI()
        {
            this.Size = new Size(900, 650);
            this.Text = "Управление на Лиги и Участници";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 247, 252);

            Label lblName = new Label { Text = "Име на лига:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtName = new TextBox { Name = "txtName", Location = new Point(20, 45), Width = 300, Font = new Font("Segoe UI", 10) };

            Label lblSeason = new Label { Text = "Сезон (напр. 2025/2026):", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtSeason = new TextBox { Name = "txtSeason", Location = new Point(20, 105), Width = 300, Font = new Font("Segoe UI", 10) };

            btnAddLeague = new Button { Text = "Добави", Location = new Point(20, 145), Size = new Size(90, 35) };
            btnEditLeague = new Button { Text = "Редактирай", Location = new Point(120, 145), Size = new Size(100, 35) };
            btnDeleteLeague = new Button { Text = "Изтрий", Location = new Point(230, 145), Size = new Size(90, 35) };

            Label lblLeagues = new Label { Text = "Списък с лиги:", Location = new Point(20, 200), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            dgvLeagues = new DataGridView { Name = "dgvLeagues", Location = new Point(20, 225), Size = new Size(300, 350) };

            Label lblParticipants = new Label { Text = "Участници в избраната лига:", Location = new Point(360, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            dgvParticipants = new DataGridView { Name = "dgvParticipants", Location = new Point(360, 45), Size = new Size(480, 260) };

            Label lblAvailable = new Label { Text = "Свободни клубове за добавяне:", Location = new Point(360, 330), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            cboAvailableClubs = new ComboBox { Name = "cboAvailableClubs", Location = new Point(360, 355), Width = 300, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            btnAddClubToLeague = new Button { Text = "Добави в лигата", Location = new Point(670, 350), Size = new Size(170, 35) };
            btnRemoveClubFromLeague = new Button { Text = "Премахни отбор", Location = new Point(360, 400), Size = new Size(480, 35) };

            this.Controls.AddRange(new Control[] {
                lblName, txtName, lblSeason, txtSeason,
                btnAddLeague, btnEditLeague, btnDeleteLeague, lblLeagues, dgvLeagues,
                lblParticipants, dgvParticipants, lblAvailable, cboAvailableClubs,
                btnAddClubToLeague, btnRemoveClubFromLeague
            });

            btnAddLeague.Click += btnAddLeague_Click;
            btnEditLeague.Click += btnEditLeague_Click;
            btnDeleteLeague.Click += btnDeleteLeague_Click;
            btnAddClubToLeague.Click += btnAddClubToLeague_Click;
            btnRemoveClubFromLeague.Click += btnRemoveClubFromLeague_Click;
        }

        private void LeaguesForm_Load(object sender, EventArgs e) { LoadLeagues(); }

        private void LoadLeagues()
        {
            try
            {
                DataTable dt = GetDataTable("SELECT LeagueId, Name AS 'Име на лига', Season AS 'Сезон' FROM leagues ORDER BY Season DESC, Name ASC");
                dgvLeagues.DataSource = dt;
                if (dgvLeagues.Columns.Contains("LeagueId")) dgvLeagues.Columns["LeagueId"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Грешка при зареждане на лиги: " + ex.Message); }
        }

        private void LoadParticipants(int leagueId)
        {
            string sql = "SELECT c.ClubId, c.Name AS 'Участващ Клуб', c.City AS 'Град' FROM clubs c JOIN league_teams lt ON c.ClubId = lt.ClubId WHERE lt.LeagueId = @leagueId ORDER BY c.Name";
            dgvParticipants.DataSource = GetDataTable(sql, new MySqlParameter("@leagueId", leagueId));
            if (dgvParticipants.Columns.Contains("ClubId")) dgvParticipants.Columns["ClubId"].Visible = false;
        }

        private void LoadAvailableClubs(int leagueId)
        {
            string sql = "SELECT ClubId, Name FROM clubs WHERE ClubId NOT IN (SELECT ClubId FROM league_teams WHERE LeagueId = @leagueId) ORDER BY Name";
            cboAvailableClubs.DataSource = GetDataTable(sql, new MySqlParameter("@leagueId", leagueId));
            cboAvailableClubs.DisplayMember = "Name";
            cboAvailableClubs.ValueMember = "ClubId";
            cboAvailableClubs.SelectedIndex = -1;
        }

        private void DgvLeagues_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLeagues.CurrentRow == null) return;

            int leagueId = Convert.ToInt32(dgvLeagues.CurrentRow.Cells["LeagueId"].Value);
            txtName.Text = dgvLeagues.CurrentRow.Cells["Име на лига"].Value.ToString();
            txtSeason.Text = dgvLeagues.CurrentRow.Cells["Сезон"].Value.ToString();

            LoadParticipants(leagueId);
            LoadAvailableClubs(leagueId);
        }

        private void btnAddLeague_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string season = txtSeason.Text.Trim();

            if (string.IsNullOrEmpty(name)) { MessageBox.Show("Името е задължително!"); return; }
            if (!Regex.IsMatch(season, @"^\d{4}/\d{4}$")) { MessageBox.Show("Формат: YYYY/YYYY!"); return; }

            ExecuteQuery("INSERT INTO leagues (Name, Season) VALUES (@name, @season)", new MySqlParameter("@name", name), new MySqlParameter("@season", season));
            LoadLeagues();
        }

        private void btnEditLeague_Click(object sender, EventArgs e)
        {
            if (dgvLeagues.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvLeagues.CurrentRow.Cells["LeagueId"].Value);
            ExecuteQuery("UPDATE leagues SET Name = @name, Season = @season WHERE LeagueId = @id",
                new MySqlParameter("@name", txtName.Text), new MySqlParameter("@season", txtSeason.Text), new MySqlParameter("@id", id));
            LoadLeagues();
        }

        private void btnDeleteLeague_Click(object sender, EventArgs e)
        {
            if (dgvLeagues.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvLeagues.CurrentRow.Cells["LeagueId"].Value);
            if (MessageBox.Show("Изтриване?", "Внимание", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ExecuteQuery("DELETE FROM leagues WHERE LeagueId = @id", new MySqlParameter("@id", id));
                LoadLeagues();
            }
        }

        private void btnAddClubToLeague_Click(object sender, EventArgs e)
        {
            if (dgvLeagues.CurrentRow == null || cboAvailableClubs.SelectedValue == null) return;
            int leagueId = Convert.ToInt32(dgvLeagues.CurrentRow.Cells["LeagueId"].Value);
            int clubId = Convert.ToInt32(cboAvailableClubs.SelectedValue);

            ExecuteQuery("INSERT INTO league_teams (LeagueId, ClubId) VALUES (@leagueId, @clubId)",
                new MySqlParameter("@leagueId", leagueId), new MySqlParameter("@clubId", clubId));

            LoadParticipants(leagueId);
            LoadAvailableClubs(leagueId);
        }

        private void btnRemoveClubFromLeague_Click(object sender, EventArgs e)
        {
            if (dgvLeagues.CurrentRow == null || dgvParticipants.CurrentRow == null) return;
            int leagueId = Convert.ToInt32(dgvLeagues.CurrentRow.Cells["LeagueId"].Value);
            int clubId = Convert.ToInt32(dgvParticipants.CurrentRow.Cells["ClubId"].Value);

            ExecuteQuery("DELETE FROM league_teams WHERE LeagueId = @leagueId AND ClubId = @clubId",
                new MySqlParameter("@leagueId", leagueId), new MySqlParameter("@clubId", clubId));

            LoadParticipants(leagueId);
            LoadAvailableClubs(leagueId);
        }

        private DataTable GetDataTable(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void ExecuteQuery(string sql, params MySqlParameter[] parameters)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("SQL грешка: " + ex.Message); }
        }

        private void StyleUI()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;

                    string text = btn.Text.ToLower();
                    if (text.Contains("изтрий") || text.Contains("премахни")) btn.BackColor = Color.FromArgb(220, 53, 69);
                    else if (text.Contains("редактирай")) btn.BackColor = Color.FromArgb(255, 193, 7);
                    else btn.BackColor = Color.FromArgb(40, 167, 69);
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.RowHeadersVisible = false;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 50, 65);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersHeight = 35;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
            }
        }
    }
}