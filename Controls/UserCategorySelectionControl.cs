using System;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_TakiLetra.Controls
{
    public partial class UserCategorySelectionControl : UserControl
    {
        public event EventHandler BooksRequested;
        public event EventHandler EBooksRequested;
        public event EventHandler AudioBooksRequested;
        public event EventHandler LogoutRequested;

        public UserCategorySelectionControl()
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
                Text = "📚 Selecionar Categoria",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 241, 241),
                AutoSize = true,
                Location = new Point(50, 30)
            };

            // Botão Livros
            var btnBooks = new Button
            {
                Text = "📖 Livros",
                Font = new Font("Segoe UI", 16F, FontStyle.Regular),
                Size = new Size(200, 80),
                Location = new Point(100, 120),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBooks.FlatAppearance.BorderSize = 0;
            btnBooks.Click += (s, e) => BooksRequested?.Invoke(this, EventArgs.Empty);

            // Botão E-Books
            var btnEBooks = new Button
            {
                Text = "💻 E-Books",
                Font = new Font("Segoe UI", 16F, FontStyle.Regular),
                Size = new Size(200, 80),
                Location = new Point(350, 120),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEBooks.FlatAppearance.BorderSize = 0;
            btnEBooks.Click += (s, e) => EBooksRequested?.Invoke(this, EventArgs.Empty);

            // Botão AudioBooks
            var btnAudioBooks = new Button
            {
                Text = "🎧 AudioBooks",
                Font = new Font("Segoe UI", 16F, FontStyle.Regular),
                Size = new Size(200, 80),
                Location = new Point(600, 120),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAudioBooks.FlatAppearance.BorderSize = 0;
            btnAudioBooks.Click += (s, e) => AudioBooksRequested?.Invoke(this, EventArgs.Empty);

            // Botão Logout
            var btnLogout = new Button
            {
                Text = "🚪 Sair",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                Size = new Size(100, 35),
                Location = new Point(50, 520),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => LogoutRequested?.Invoke(this, EventArgs.Empty);

            this.Controls.AddRange(new Control[] { lblTitle, btnBooks, btnEBooks, btnAudioBooks, btnLogout });
        }
    }
}