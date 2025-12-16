using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra.Controls
{
    public partial class AdminBookManagementControl : UserControl
    {
        public event EventHandler BackRequested;

        private DataGridView dataGridViewBooks;
        private ComboBox cmbFilterType;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnBack;
        private Label lblStatus;

        public AdminBookManagementControl()
        {
            InitializeComponent();
            InitializeCustomControls();
            LoadBooks();
        }

        private void InitializeCustomControls()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Size = new Size(1000, 700);

            // Título
            var lblTitle = new Label
            {
                Text = "📚 Administração de Produtos",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 241, 241),
                AutoSize = true,
                Location = new Point(50, 30)
            };

            // Filtros
            var lblFilter = new Label
            {
                Text = "Filtrar por tipo:",
                ForeColor = Color.White,
                Location = new Point(50, 80),
                Size = new Size(100, 23)
            };

            cmbFilterType = new ComboBox
            {
                Location = new Point(160, 80),
                Size = new Size(120, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterType.Items.AddRange(new[] { "Todos", "Book", "EBook", "AudioBook" });
            cmbFilterType.SelectedIndex = 0;
            cmbFilterType.SelectedIndexChanged += (s, e) => LoadBooks();

            // Pesquisa
            var lblSearch = new Label
            {
                Text = "Pesquisar:",
                ForeColor = Color.White,
                Location = new Point(300, 80),
                Size = new Size(80, 23)
            };

            txtSearch = new TextBox
            {
                Location = new Point(390, 80),
                Size = new Size(200, 23),
                Font = new Font("Segoe UI", 9F)
            };
            txtSearch.TextChanged += (s, e) => LoadBooks();

            // DataGridView - altura reduzida
            dataGridViewBooks = new DataGridView
            {
                Location = new Point(50, 120),
                Size = new Size(900, 280), // Reduzido de 380 para 280
                BackColor = Color.White, // Fundo branco para contraste
                ForeColor = Color.Black, // Texto preto por padrão
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.Both,
                GridColor = Color.LightGray
            };
            
            // Estilo do cabeçalho
            dataGridViewBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dataGridViewBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Estilo das células padrão (não selecionadas)
            dataGridViewBooks.DefaultCellStyle.BackColor = Color.White;
            dataGridViewBooks.DefaultCellStyle.ForeColor = Color.Black;
            dataGridViewBooks.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            // Estilo das linhas alternadas
            dataGridViewBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dataGridViewBooks.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            // Estilo das células selecionadas
            dataGridViewBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(59, 2, 112);
            dataGridViewBooks.DefaultCellStyle.SelectionForeColor = Color.White;

            // Botões posicionados abaixo do DataGridView
            int buttonY = 420; // Posição Y dos botões ajustada para ficar abaixo do DataGridView

            // Botão Adicionar
            btnAdd = new Button
            {
                Text = "➕ Adicionar Produto",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(50, buttonY),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            // Botão Editar
            btnEdit = new Button
            {
                Text = "✏️ Editar",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(220, buttonY),
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;

            // Botão Eliminar
            btnDelete = new Button
            {
                Text = "🗑️ Eliminar",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(340, buttonY),
                BackColor = Color.FromArgb(220, 20, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            // Botão Atualizar
            btnRefresh = new Button
            {
                Text = "🔄 Atualizar",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(460, buttonY),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => { LoadBooks(); lblStatus.Text = "Lista atualizada."; };

            // Botão Voltar
            btnBack = new Button
            {
                Text = "← Voltar",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(850, buttonY),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);

            // Status - posicionado abaixo dos botões
            lblStatus = new Label
            {
                Text = "Clique em 'Adicionar Produto' para começar...",
                ForeColor = Color.LightGray,
                Location = new Point(50, buttonY + 50), // 50 pixels abaixo dos botões
                Size = new Size(800, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic)
            };

            // Adicionar todos os controles
            this.Controls.AddRange(new Control[] 
            { 
                lblTitle, lblFilter, cmbFilterType, lblSearch, txtSearch,
                dataGridViewBooks, btnAdd, btnEdit, btnDelete, btnRefresh, btnBack, lblStatus 
            });
        }

        private void LoadBooks()
        {
            try
            {
                var books = BookData.LoadBooks();

                // Aplicar filtro por tipo
                string filterType = cmbFilterType.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(filterType) && filterType != "Todos")
                {
                    books = books.Where(b => (b.Type ?? "Book").Equals(filterType, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                // Aplicar filtro de pesquisa
                string searchTerm = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    books = books.Where(b =>
                        (b.Title ?? "").IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (b.Author ?? "").IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (b.Category ?? "").IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (b.ISBN ?? "").IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0
                    ).ToList();
                }

                // Criar dados para exibição
                var displayBooks = books.Select(b => new
                {
                    ID = !string.IsNullOrEmpty(b.ISBN) ? b.ISBN : b.Id ?? "N/A",
                    Título = b.Title ?? "Sem título",
                    Autor = b.Author ?? "Autor desconhecido",
                    Categoria = b.Category ?? "Sem categoria",
                    Tipo = b.Type ?? "Book",
                    Stock = b.Stock,
                    Preço = b.Price.ToString("C2"), // Formato monetário com 2 casas decimais
                    Descrição = !string.IsNullOrEmpty(b.Description) && b.Description.Length > 50 
                               ? b.Description.Substring(0, 47) + "..." 
                               : b.Description ?? "Sem descrição"
                }).ToList();

                dataGridViewBooks.DataSource = displayBooks;

                // Ajustar largura das colunas para caberem na tela
                if (dataGridViewBooks.Columns.Count > 0)
                {
                    if (dataGridViewBooks.Columns.Contains("ID"))
                        dataGridViewBooks.Columns["ID"].Width = 85;
                    if (dataGridViewBooks.Columns.Contains("Título"))
                        dataGridViewBooks.Columns["Título"].Width = 160;
                    if (dataGridViewBooks.Columns.Contains("Autor"))
                        dataGridViewBooks.Columns["Autor"].Width = 120;
                    if (dataGridViewBooks.Columns.Contains("Categoria"))
                        dataGridViewBooks.Columns["Categoria"].Width = 90;
                    if (dataGridViewBooks.Columns.Contains("Tipo"))
                        dataGridViewBooks.Columns["Tipo"].Width = 70;
                    if (dataGridViewBooks.Columns.Contains("Stock"))
                        dataGridViewBooks.Columns["Stock"].Width = 50;
                    if (dataGridViewBooks.Columns.Contains("Preço"))
                        dataGridViewBooks.Columns["Preço"].Width = 70;
                    if (dataGridViewBooks.Columns.Contains("Descrição"))
                        dataGridViewBooks.Columns["Descrição"].Width = 235;
                }

                lblStatus.Text = books.Count > 0 
                    ? $"Total: {books.Count} produto(s) encontrado(s)"
                    : "Nenhum produto encontrado. Clique em 'Adicionar Produto' para começar.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Erro ao carregar produtos: {ex.Message}";
                MessageBox.Show($"Erro ao carregar produtos:\n{ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new BookEditForm(null))
                {
                    form.StartPosition = FormStartPosition.CenterParent;
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        var books = BookData.LoadBooks();
                        
                        // Gerar ISBN se não existir
                        if (string.IsNullOrEmpty(form.BookData.ISBN))
                        {
                            form.BookData.ISBN = GenerateISBN();
                        }

                        books.Add(form.BookData);
                        BookData.SaveBooks(books);
                        LoadBooks();
                        lblStatus.Text = $"Produto '{form.BookData.Title}' adicionado com sucesso.";
                        
                        MessageBox.Show("Produto adicionado com sucesso!", "Sucesso", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Erro ao adicionar produto: {ex.Message}";
                MessageBox.Show($"Erro ao adicionar produto:\n{ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewBooks.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecione um produto para editar.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedId = dataGridViewBooks.SelectedRows[0].Cells["ID"].Value?.ToString();
                if (string.IsNullOrEmpty(selectedId))
                {
                    MessageBox.Show("ID do produto não encontrado.", "Erro", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var books = BookData.LoadBooks();
                var selectedBook = books.FirstOrDefault(b => 
                    (b.ISBN == selectedId) || (b.Id == selectedId));

                if (selectedBook == null)
                {
                    MessageBox.Show("Produto não encontrado.", "Erro", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var form = new BookEditForm(selectedBook))
                {
                    form.StartPosition = FormStartPosition.CenterParent;
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        var bookIndex = books.FindIndex(b => 
                            (b.ISBN == selectedId) || (b.Id == selectedId));
                        
                        if (bookIndex >= 0)
                        {
                            books[bookIndex] = form.BookData;
                            BookData.SaveBooks(books);
                            LoadBooks();
                            lblStatus.Text = $"Produto '{form.BookData.Title}' atualizado com sucesso.";
                            
                            MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Erro ao editar produto: {ex.Message}";
                MessageBox.Show($"Erro ao editar produto:\n{ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewBooks.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, selecione um produto para eliminar.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedId = dataGridViewBooks.SelectedRows[0].Cells["ID"].Value?.ToString();
                string title = dataGridViewBooks.SelectedRows[0].Cells["Título"].Value?.ToString();

                if (string.IsNullOrEmpty(selectedId))
                {
                    MessageBox.Show("ID do produto não encontrado.", "Erro", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = MessageBox.Show(
                    $"Tem a certeza que deseja eliminar o produto:\n\n'{title}'?\n\nEsta ação não pode ser desfeita.",
                    "Confirmar Eliminação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2
                );

                if (result == DialogResult.Yes)
                {
                    var books = BookData.LoadBooks();
                    int removedCount = books.RemoveAll(b => 
                        (b.ISBN == selectedId) || (b.Id == selectedId));
                    
                    if (removedCount > 0)
                    {
                        BookData.SaveBooks(books);
                        LoadBooks();
                        lblStatus.Text = $"Produto '{title}' eliminado com sucesso.";
                        
                        MessageBox.Show("Produto eliminado com sucesso!", "Sucesso", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Produto não encontrado para eliminação.", "Erro", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Erro ao eliminar produto: {ex.Message}";
                MessageBox.Show($"Erro ao eliminar produto:\n{ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateISBN()
        {
            // Gerar um ISBN simples para demonstração
            var random = new Random();
            return $"978-{random.Next(1000, 9999)}-{random.Next(100000, 999999)}";
        }
    }
}