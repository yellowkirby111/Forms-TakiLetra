using System;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_TakiLetra.Controls
{
    public partial class UserCategorySelectionControl : UserControl
    {
        public event EventHandler LogoutRequested;
        public event EventHandler BooksRequested;
        public event EventHandler EBooksRequested;
        public event EventHandler AudioBooksRequested;

        public UserCategorySelectionControl()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Size = new Size(800, 600);

            // Título principal
            var lblTitle = new Label
            {
                Text = "Selecione uma Categoria",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 241, 241),
                AutoSize = true,
                Location = new Point(250, 50)
            };

            // Subtítulo
            var lblSubtitle = new Label
            {
                Text = "Escolha o tipo de conteúdo que deseja explorar:",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 200, 200),
                AutoSize = true,
                Location = new Point(220, 90)
            };

            // Botão para Livros
            var btnBooks = new Button
            {
                Text = "?? Livros",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Size = new Size(200, 80),
                Location = new Point(100, 180),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.FromArgb(255, 241, 241),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBooks.FlatAppearance.BorderSize = 0;
            btnBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 20, 140);
            btnBooks.Click += (s, e) => BooksRequested?.Invoke(this, EventArgs.Empty);

            // Botão para E-books
            var btnEBooks = new Button
            {
                Text = "?? E-books",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Size = new Size(200, 80),
                Location = new Point(320, 180),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.FromArgb(255, 241, 241),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEBooks.FlatAppearance.BorderSize = 0;
            btnEBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 20, 140);
            btnEBooks.Click += (s, e) => EBooksRequested?.Invoke(this, EventArgs.Empty);

            // Botão para Audiobooks
            var btnAudioBooks = new Button
            {
                Text = "?? Audiobooks",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Size = new Size(200, 80),
                Location = new Point(540, 180),
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.FromArgb(255, 241, 241),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAudioBooks.FlatAppearance.BorderSize = 0;
            btnAudioBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 20, 140);
            btnAudioBooks.Click += (s, e) => AudioBooksRequested?.Invoke(this, EventArgs.Empty);

            // Descrições das categorias
            var lblBooksDesc = new Label
            {
                Text = "Explore nossa\ncoleção de livros\nfísicos",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 180, 180),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(200, 60),
                Location = new Point(100, 270)
            };

            var lblEBooksDesc = new Label
            {
                Text = "Acesse livros\ndigitais para\nleitura online",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 180, 180),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(200, 60),
                Location = new Point(320, 270)
            };

            var lblAudioBooksDesc = new Label
            {
                Text = "Ouça seus livros\nfavoritos com\nnarradores profissionais",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 180, 180),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(200, 60),
                Location = new Point(540, 270)
            };

            // Botão de Logout
            var btnLogout = new Button
            {
                Text = "Sair",
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                Size = new Size(100, 35),
                Location = new Point(350, 420),
                BackColor = Color.FromArgb(150, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 70, 70);
            btnLogout.Click += (s, e) => LogoutRequested?.Invoke(this, EventArgs.Empty);

            // Adicionar controles ao UserControl
            this.Controls.AddRange(new Control[] {
                lblTitle, lblSubtitle,
                btnBooks, btnEBooks, btnAudioBooks,
                lblBooksDesc, lblEBooksDesc, lblAudioBooksDesc,
                btnLogout
            });
        }
    }

    partial class UserCategorySelectionControl
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // UserCategorySelectionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "UserCategorySelectionControl";
            this.Size = new System.Drawing.Size(800, 600);
            this.ResumeLayout(false);
        }

        #endregion
    }
}