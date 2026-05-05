using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            // Важно: Ако ползваш Designer, този ред трябва да е тук. 
            // Ако си изтрил всичко от Designer.cs, можеш да го махнеш.
            InitializeComponent();
            SetupLayout();
        }

        private void SetupLayout()
        {
            this.Text = "Футболен Мениджър - Главно Меню";
            this.Size = new Size(400, 550); // Малко по-високо заради новите бутони
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(41, 50, 65);

            Label lblTitle = new Label
            {
                Text = "УПРАВЛЕНИЕ НА СИСТЕМАТА",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80
            };

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(50, 20, 50, 20),
                WrapContents = false
            };

            // Добавяме всички бутони един по един
            panel.Controls.Add(CreateMenuButton("КЛУБОВЕ", (s, e) => { new Form1().Show(); }));
            panel.Controls.Add(CreateMenuButton("ИГРАЧИ", (s, e) => { new PlayersForm().Show(); }));
            panel.Controls.Add(CreateMenuButton("ТРАНСФЕРИ", (s, e) => { new TransfersForm().Show(); }));
            panel.Controls.Add(CreateMenuButton("ЛИГИ", (s, e) => { new LeaguesForm().Show(); }));

            this.Controls.Add(panel);
            this.Controls.Add(lblTitle);
        }

        private Button CreateMenuButton(string text, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Width = 280,
                Height = 60,
                Margin = new Padding(0, 10, 0, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(61, 90, 128),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;

            // Ефект при посочване с мишката
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(152, 193, 217);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(61, 90, 128);

            return btn;
        }
    }
}