using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra
{
    public partial class BookEditForm : Form
    {
        public BookData BookData { get; private set; }

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtCategory;
        private TextBox txtISBN;
        private TextBox txtDescription;
        private NumericUpDown numStock;
        private NumericUpDown numPrice;
        private ComboBox cmbType;
        private TextBox txtFormat;
        private TextBox txtDuration;
        private TextBox txtNarrator;
        private Button btnSave;
        private Button btnCancel;

        public BookEditForm(BookData bookData)
        {
            InitializeComponent();
            InitializeCustomControls();
            
            if (bookData != null)
            {
                BookData = new BookData
                {
                    Id = bookData.Id,
                    Title = bookData.Title,
                    Author = bookData.Author,
                    Category = bookData.Category,
                    ISBN = bookData.ISBN,
                    Description = bookData.Description,
                    Stock = bookData.Stock,
                    Price = bookData.Price,
                    Type = bookData.Type,
                    Format = bookData.Format,
                    Duration = bookData.Duration,
                    Narrator = bookData.Narrator
                };
                LoadBookData();
            }
            else
            {
                BookData = new BookData();
                this.Text = "Adicionar Produto";
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Editar Produto";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ResumeLayout(false);
        }

        private void InitializeCustomControls()
        {
            int yPos = 20;
            int spacing = 35;

            // Título
            CreateLabelAndTextBox("Título:", ref txtTitle, yPos);
            yPos += spacing;

            // Autor
            CreateLabelAndTextBox("Autor:", ref txtAuthor, yPos);
            yPos += spacing;

            // Categoria
            CreateLabelAndTextBox("Categoria:", ref txtCategory, yPos);
            yPos += spacing;

            // ISBN
            CreateLabelAndTextBox("ISBN:", ref txtISBN, yPos);
            yPos += spacing;

            // Tipo
            var lblType = new Label
            {
                Text = "Tipo:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(80, 23)
            };
            
            cmbType = new ComboBox
            {
                Location = new Point(110, yPos),
                Size = new Size(350, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbType.Items.AddRange(new[] { "Book", "EBook", "AudioBook" });
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += CmbType_SelectedIndexChanged;

            this.Controls.AddRange(new Control[] { lblType, cmbType });
            yPos += spacing;

            // Stock
            var lblStock = new Label
            {
                Text = "Stock:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(80, 23)
            };

            numStock = new NumericUpDown
            {
                Location = new Point(110, yPos),
                Size = new Size(100, 23),
                Minimum = 0,
                Maximum = 9999,
                Value = 0
            };

            this.Controls.AddRange(new Control[] { lblStock, numStock });
            yPos += spacing;

            // Preço
            var lblPrice = new Label
            {
                Text = "Preço (€):",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(80, 23)
            };

            numPrice = new NumericUpDown
            {
                Location = new Point(110, yPos),
                Size = new Size(100, 23),
                Minimum = 0,
                Maximum = 9999,
                DecimalPlaces = 2,
                Value = 0
            };

            this.Controls.AddRange(new Control[] { lblPrice, numPrice });
            yPos += spacing;

            // Formato (para EBooks)
            CreateLabelAndTextBox("Formato:", ref txtFormat, yPos);
            yPos += spacing;

            // Duração (para AudioBooks)
            CreateLabelAndTextBox("Duração:", ref txtDuration, yPos);
            yPos += spacing;

            // Narrador (para AudioBooks)
            CreateLabelAndTextBox("Narrador:", ref txtNarrator, yPos);
            yPos += spacing;

            // Descrição
            var lblDescription = new Label
            {
                Text = "Descrição:",
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(80, 23)
            };

            txtDescription = new TextBox
            {
                Location = new Point(110, yPos),
                Size = new Size(350, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            this.Controls.AddRange(new Control[] { lblDescription, txtDescription });
            yPos += 80;

            // Botões
            btnSave = new Button
            {
                Text = "Salvar",
                Size = new Size(100, 30),
                Location = new Point(250, yPos),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancelar",
                Size = new Size(100, 30),
                Location = new Point(360, yPos),
                BackColor = Color.FromArgb(220, 20, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });

            UpdateFieldsVisibility();
        }

        private void CreateLabelAndTextBox(string labelText, ref TextBox textBox, int yPos)
        {
            var label = new Label
            {
                Text = labelText,
                ForeColor = Color.White,
                Location = new Point(20, yPos),
                Size = new Size(80, 23)
            };

            textBox = new TextBox
            {
                Location = new Point(110, yPos),
                Size = new Size(350, 23)
            };

            this.Controls.AddRange(new Control[] { label, textBox });
        }

        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFieldsVisibility();
        }

        private void UpdateFieldsVisibility()
        {
            string selectedType = cmbType.SelectedItem?.ToString() ?? "Book";
            
            // Mostrar/ocultar campos específicos baseado no tipo
            txtFormat.Visible = selectedType == "EBook";
            txtDuration.Visible = selectedType == "AudioBook";
            txtNarrator.Visible = selectedType == "AudioBook";

            // Encontrar e mostrar/ocultar labels correspondentes
            foreach (Control control in this.Controls)
            {
                if (control is Label label)
                {
                    if (label.Text == "Formato:" && txtFormat != null)
                        label.Visible = txtFormat.Visible;
                    else if (label.Text == "Duração:" && txtDuration != null)
                        label.Visible = txtDuration.Visible;
                    else if (label.Text == "Narrador:" && txtNarrator != null)
                        label.Visible = txtNarrator.Visible;
                }
            }
        }

        private void LoadBookData()
        {
            if (BookData == null) return;

            txtTitle.Text = BookData.Title ?? "";
            txtAuthor.Text = BookData.Author ?? "";
            txtCategory.Text = BookData.Category ?? "";
            txtISBN.Text = BookData.ISBN ?? "";
            txtDescription.Text = BookData.Description ?? "";
            numStock.Value = BookData.Stock;
            numPrice.Value = BookData.Price;
            
            if (!string.IsNullOrEmpty(BookData.Type))
                cmbType.SelectedItem = BookData.Type;
                
            txtFormat.Text = BookData.Format ?? "";
            txtDuration.Text = BookData.Duration ?? "";
            txtNarrator.Text = BookData.Narrator ?? "";
            
            UpdateFieldsVisibility();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Por favor, insira um título para o produto.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Por favor, insira um autor para o produto.", "Campo Obrigatório", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookData.Title = txtTitle.Text.Trim();
            BookData.Author = txtAuthor.Text.Trim();
            BookData.Category = txtCategory.Text.Trim();
            BookData.ISBN = txtISBN.Text.Trim();
            BookData.Description = txtDescription.Text.Trim();
            BookData.Stock = (int)numStock.Value;
            BookData.Price = numPrice.Value;
            BookData.Type = cmbType.SelectedItem?.ToString() ?? "Book";
            BookData.Format = txtFormat.Text.Trim();
            BookData.Duration = txtDuration.Text.Trim();
            BookData.Narrator = txtNarrator.Text.Trim();

            // Gerar ID se não existir
            if (string.IsNullOrEmpty(BookData.Id))
            {
                BookData.Id = Guid.NewGuid().ToString();
            }
        }
    }
}