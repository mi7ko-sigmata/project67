using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class PlayersForm : Form
    {
        public PlayersForm()
        {
            InitializeComponent();
            StyleUI(); // Извикваме дизайна

            // тук остават другите ти неща като cboClubFilter() и т.н.
        }

        // Постави този метод някъде в класа PlayersForm
        private void StyleUI()
        {
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 252);

            foreach (System.Windows.Forms.Control ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Button btn)
                {
                    btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = System.Drawing.Color.White;
                    btn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                    btn.Cursor = System.Windows.Forms.Cursors.Hand;

                    string text = btn.Text.ToLower();
                    if (text.Contains("изтрий") || text.Contains("изчисти"))
                        btn.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
                    else if (text.Contains("редактирай"))
                    {
                        btn.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
                        btn.ForeColor = System.Drawing.Color.White;
                    }
                    else if (text.Contains("зареди") || text.Contains("търси"))
                        btn.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
                    else
                        btn.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
                }
                else if (ctrl is System.Windows.Forms.DataGridView dgv)
                {
                    dgv.BackgroundColor = System.Drawing.Color.White;
                    dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
                    dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215);
                    dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
                    dgv.RowHeadersVisible = false;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 50, 65);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                    dgv.ColumnHeadersHeight = 35;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
                }
            }
        }
       

        // 1. Правим си специален метод, който само зарежда клубовете
        private void LoadClubsIntoComboBox()
        {
            // Взимаме ID-то и Името на клуба от базата данни
            string sql = "SELECT ClubId, Name FROM clubs";
            System.Data.DataTable dt = Db.GetDataTable(sql);

            // Свързваме данните с падащото меню (cboClubFilter)
            cboClubFilter.DataSource = dt;
            cboClubFilter.DisplayMember = "Name";
            cboClubFilter.ValueMember = "ClubId";
        }

        // 2. Когато формата се зарежда, викаме нашия метод
        private void PlayersForm_Load(object sender, EventArgs e)
        {
            LoadClubsIntoComboBox(); // Тук вече не свети червено!
        }

        // 3. Този метод засега го оставяш празен
        private void cboClubFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Тук по-късно може да сложим код за филтриране на играчите по клуб
        }

       
            private void LoadClubsIntoComboBoxes()
        {
            string sql = "SELECT ClubId, Name FROM clubs";

            // Пълним горното меню (Филтъра)
            System.Data.DataTable dtFilter = Db.GetDataTable(sql);
            cboClubFilter.DataSource = dtFilter;
            cboClubFilter.DisplayMember = "Name";
            cboClubFilter.ValueMember = "ClubId";

            // Пълним дясното меню (За добавяне/редактиране)
            System.Data.DataTable dtEdit = Db.GetDataTable(sql);
            cboClub.DataSource = dtEdit;
            cboClub.DisplayMember = "Name";
            cboClub.ValueMember = "ClubId";
        }
    }

        // Тук по-късно ще пишем кода за бутоните (btnAdd_Click и т.н.)
    
}