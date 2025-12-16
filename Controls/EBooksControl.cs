using System;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_TakiLetra.Controls
{
    public partial class EBooksControl : UserControl
    {
        public event EventHandler BackRequested;

        public EBooksControl()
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
                Text = "📱 E-books",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 241, 241),
                AutoSize = true,
                Location = new Point(50, 30)
            };

            // Lista de e-books (placeholder)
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

            listView.Columns.Add("Título", 300);
            listView.Columns.Add("Autor", 200);
            listView.Columns.Add("Gênero", 120);
            listView.Columns.Add("Formato", 80);

            // Adicionar alguns e-books de exemplo
            var item1 = new ListViewItem("O Hobbit - Edição Digital");
            item1.SubItems.Add("J.R.R. Tolkien");
            item1.SubItems.Add("Fantasia");
            item1.SubItems.Add("PDF/EPUB");

            var item2 = new ListViewItem("1984 - E-book");
            item2.SubItems.Add("George Orwell");
            item2.SubItems.Add("Ficção");
            item2.SubItems.Add("PDF/EPUB");

            var item3 = new ListViewItem("Dom Casmurro Digital");
            item3.SubItems.Add("Machado de Assis");
            item3.SubItems.Add("Literatura");
            item3.SubItems.Add("PDF");

            listView.Items.AddRange(new ListViewItem[] { item1, item2, item3 });

            // Botão Voltar
            var btnBack = new Button
            {
                Text = "← Voltar",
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