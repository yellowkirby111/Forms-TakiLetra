using System;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_TakiLetra.Controls
{
    public partial class AudioBooksControl : UserControl
    {
        public event EventHandler BackRequested;

        public AudioBooksControl()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);

            // Título
            var lblTitle = new Label
            {
                Text = "?? Audiobooks",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 241, 241),
                AutoSize = true,
                Location = new Point(50, 30)
            };

            // Lista de audiobooks (placeholder)
            var listView = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Location = new Point(50, 100),
                Size = new Size(700, 400),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.FromArgb(255, 241, 241),
                Font = new Font("Calibri", 10F, FontStyle.Regular)
            };

            listView.Columns.Add("Título", 280);
            listView.Columns.Add("Autor", 180);
            listView.Columns.Add("Narrador", 150);
            listView.Columns.Add("Duração", 90);

            // Adicionar alguns audiobooks de exemplo
            var item1 = new ListViewItem("Harry Potter e a Pedra Filosofal");
            item1.SubItems.Add("J.K. Rowling");
            item1.SubItems.Add("Selton Mello");
            item1.SubItems.Add("8h 33min");

            var item2 = new ListViewItem("O Pequeno Príncipe");
            item2.SubItems.Add("Antoine de Saint-Exupéry");
            item2.SubItems.Add("Cláudio Galvan");
            item2.SubItems.Add("2h 15min");

            var item3 = new ListViewItem("Sapiens - Uma Breve História da Humanidade");
            item3.SubItems.Add("Yuval Noah Harari");
            item3.SubItems.Add("Ricardo Rocha");
            item3.SubItems.Add("15h 17min");

            listView.Items.AddRange(new ListViewItem[] { item1, item2, item3 });

            // Botão Voltar
            var btnBack = new Button
            {
                Text = "? Voltar",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                Size = new Size(100, 35),
                Location = new Point(50, 520),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);

            this.Controls.AddRange(new Control[] { lblTitle, listView, btnBack });
        }
    }
}