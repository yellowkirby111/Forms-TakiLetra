using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra.Controls
{
    public partial class BookEditForm : Form
    {
        public BookData BookData { get; private set; }
        private readonly bool _isNewBook;

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtISBN;
        private ComboBox cmbCategory;
        private ComboBox cmbType;
        private NumericUpDown nudStock;
        private NumericUpDown nudPrice;
        private TextBox txtDescription;
        private TextBox txtFormat;
        private TextBox txtDuration;
        private TextBox txtNarrator;
        private Button btnSave;
        private Button btnCancel;
        private Label lblFormat;
        private Label lblDuration;
        private Label lblNarrator;

        public BookEditForm(BookData book)
        {
            _isNewBook = book == null;
            BookData = book ?? new BookData 
            { 
                Id = BookData.GenerateId(), 
                Type = "Book",
                Stock = 1,
                Price = 0.00m
            };
            
            InitializeComponent();
            InitializeCustomControls();
            LoadData();
        }

        private void InitializeCustomControls()
        {
            this.Text = _isNewBook ? "Adicionar Produto" : "Editar Produto";
            this.Size = new Size(520, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ShowInTaskbar = false;

            int yPos = 20;
            const int labelWidth = 100;
            const int controlWidth = 320;
            const int spacing = 35;
            const int leftMargin = 20;
            const int controlLeft = leftMargin + labelWidth + 10;

            // Título do formulário
            var formTitle = new Label
            {
                Text = _isNewBook ? "Adicionar Novo Produto" : "Editar Produto",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(leftMargin, yPos)
            };
            this.Controls.Add(formTitle);
            yPos += 40;

            // Título do produto
            var lblTitle = new Label 
            { 
                Text = "Título *:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            txtTitle = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.AddRange(new Control[] { lblTitle, txtTitle });
            yPos += spacing;

            // Autor
            var lblAuthor = new Label 
            { 
                Text = "Autor *:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            txtAuthor = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.AddRange(new Control[] { lblAuthor, txtAuthor });
            yPos += spacing;

            // ISBN
            var lblISBN = new Label 
            { 
                Text = "ISBN (opcional):", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            txtISBN = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Font = new Font("Segoe UI", 9F)
            };
            // Adicionar dica como tooltip em vez de PlaceholderText
            var isbnTooltip = new ToolTip();
            isbnTooltip.SetToolTip(txtISBN, "Será gerado automaticamente se deixado vazio");
            
            this.Controls.AddRange(new Control[] { lblISBN, txtISBN });
            yPos += spacing;

            // Categoria
            var lblCategory = new Label 
            { 
                Text = "Categoria *:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            cmbCategory = new ComboBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            cmbCategory.Items.AddRange(new[] 
            { 
                "Literatura", "Ficção", "Fantasia", "Romance", "Mistério", 
                "História", "Biografias", "Ciência", "Técnico", "Infantil",
                "Terror", "Aventura", "Drama", "Comédia"
            });
            this.Controls.AddRange(new Control[] { lblCategory, cmbCategory });
            yPos += spacing;

            // Tipo
            var lblType = new Label 
            { 
                Text = "Tipo *:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            cmbType = new ComboBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            cmbType.Items.AddRange(new[] { "Book", "EBook", "AudioBook" });
            cmbType.SelectedIndexChanged += CmbType_SelectedIndexChanged;
            this.Controls.AddRange(new Control[] { lblType, cmbType });
            yPos += spacing;

            // Stock
            var lblStock = new Label 
            { 
                Text = "Stock *:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            nudStock = new NumericUpDown 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Maximum = 9999,
                Minimum = 0,
                Value = 1,
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.AddRange(new Control[] { lblStock, nudStock });
            yPos += spacing;

            // Preço
            var lblPrice = new Label 
            { 
                Text = "Preço (€) *:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            nudPrice = new NumericUpDown 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Maximum = 9999,
                Minimum = 0,
                DecimalPlaces = 2,
                Increment = 0.50m,
                Value = 0.00m,
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.AddRange(new Control[] { lblPrice, nudPrice });
            yPos += spacing;

            // Descrição
            var lblDescription = new Label 
            { 
                Text = "Descrição:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            txtDescription = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 70),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9F)
            };
            // Simular placeholder com evento Enter/Leave
            SetupPlaceholder(txtDescription, "Descrição opcional do produto...");
            
            this.Controls.AddRange(new Control[] { lblDescription, txtDescription });
            yPos += 85;

            // Campos específicos por tipo (inicialmente ocultos)
            
            // Formato (para eBooks e AudioBooks)
            lblFormat = new Label 
            { 
                Text = "Formato:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            txtFormat = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            this.Controls.AddRange(new Control[] { lblFormat, txtFormat });
            yPos += spacing;

            // Duração (para AudioBooks)
            lblDuration = new Label 
            { 
                Text = "Duração:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            txtDuration = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            // Tooltip para duração
            var durationTooltip = new ToolTip();
            durationTooltip.SetToolTip(txtDuration, "Ex: 5h 30min");
            
            this.Controls.AddRange(new Control[] { lblDuration, txtDuration });
            yPos += spacing;

            // Narrador (para AudioBooks)
            lblNarrator = new Label 
            { 
                Text = "Narrador:", 
                Location = new Point(leftMargin, yPos), 
                Size = new Size(labelWidth, 23), 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            txtNarrator = new TextBox 
            { 
                Location = new Point(controlLeft, yPos), 
                Size = new Size(controlWidth, 23),
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            this.Controls.AddRange(new Control[] { lblNarrator, txtNarrator });
            yPos += spacing + 20;

            // Botões
            btnSave = new Button 
            { 
                Text = _isNewBook ? "Adicionar" : "Guardar", 
                Location = new Point(controlLeft + 150, yPos), 
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button 
            { 
                Text = "Cancelar", 
                Location = new Point(controlLeft + 250, yPos), 
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        // Método para simular placeholder em .NET Framework
        private void SetupPlaceholder(TextBox textBox, string placeholderText)
        {
            textBox.Text = placeholderText;
            textBox.ForeColor = Color.Gray;
            textBox.Tag = placeholderText;

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholderText)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholderText;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbType.SelectedItem?.ToString();
            
            // Mostrar/ocultar campos baseados no tipo
            bool isEBook = selectedType == "EBook";
            bool isAudioBook = selectedType == "AudioBook";
            
            lblFormat.Visible = txtFormat.Visible = isEBook || isAudioBook;
            lblDuration.Visible = txtDuration.Visible = isAudioBook;
            lblNarrator.Visible = txtNarrator.Visible = isAudioBook;

            // Definir valores padrão para formato
            if (isEBook && string.IsNullOrEmpty(txtFormat.Text))
                txtFormat.Text = "PDF/EPUB";
            else if (isAudioBook && string.IsNullOrEmpty(txtFormat.Text))
                txtFormat.Text = "MP3";
        }

        private void LoadData()
        {
            if (BookData != null)
            {
                txtTitle.Text = BookData.Title ?? string.Empty;
                txtAuthor.Text = BookData.Author ?? string.Empty;
                txtISBN.Text = BookData.ISBN ?? string.Empty;
                
                if (!string.IsNullOrEmpty(BookData.Category) && cmbCategory.Items.Contains(BookData.Category))
                    cmbCategory.SelectedItem = BookData.Category;
                
                if (!string.IsNullOrEmpty(BookData.Type) && cmbType.Items.Contains(BookData.Type))
                    cmbType.SelectedItem = BookData.Type;
                else
                    cmbType.SelectedItem = "Book";
                
                nudStock.Value = BookData.Stock;
                nudPrice.Value = BookData.Price;
                
                // Tratar o campo de descrição com placeholder
                if (!string.IsNullOrEmpty(BookData.Description))
                {
                    txtDescription.Text = BookData.Description;
                    txtDescription.ForeColor = Color.Black;
                }
                
                txtFormat.Text = BookData.Format ?? string.Empty;
                txtDuration.Text = BookData.Duration ?? string.Empty;
                txtNarrator.Text = BookData.Narrator ?? string.Empty;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validação dos campos obrigatórios
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Por favor, insira o título do produto.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Por favor, insira o autor do produto.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecione uma categoria.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            if (cmbType.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecione um tipo de produto.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbType.Focus();
                return;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Por favor, insira um preço maior que zero.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrice.Focus();
                return;
            }

            // Validações específicas por tipo
            string selectedType = cmbType.SelectedItem.ToString();
            if (selectedType == "AudioBook")
            {
                if (string.IsNullOrWhiteSpace(txtDuration.Text))
                {
                    MessageBox.Show("Por favor, insira a duração do AudioBook.", "Campo Obrigatório", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDuration.Focus();
                    return;
                }
            }

            try
            {
                // Atualizar dados do produto
                BookData.Title = txtTitle.Text.Trim();
                BookData.Author = txtAuthor.Text.Trim();
                BookData.ISBN = string.IsNullOrWhiteSpace(txtISBN.Text) ? null : txtISBN.Text.Trim();
                BookData.Category = cmbCategory.SelectedItem.ToString();
                BookData.Type = selectedType;
                BookData.Stock = (int)nudStock.Value;
                BookData.Price = nudPrice.Value;
                
                // Tratar o campo de descrição - verificar se não é o placeholder
                var description = txtDescription.Text.Trim();
                var placeholderText = txtDescription.Tag?.ToString();
                BookData.Description = description == placeholderText ? string.Empty : description;
                
                BookData.Format = txtFormat.Text.Trim();
                BookData.Duration = txtDuration.Text.Trim();
                BookData.Narrator = txtNarrator.Text.Trim();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao guardar produto:\n{ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}