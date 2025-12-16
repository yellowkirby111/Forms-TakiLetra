using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra.Controls
{
    public partial class AdminUserManagementControl : UserControl
    {
        public event EventHandler LogoutRequested;
        public event EventHandler BookManagementRequested; // Adicionado evento ausente

        public AdminUserManagementControl()
        {
            InitializeComponent();
            LoadUsers();
            ApplyStyles();
            AddBookManagementButton(); // Adicionar esta linha
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(59, 2, 112);
            dataGridViewUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUsers.MultiSelect = false;
            dataGridViewUsers.AllowUserToAddRows = false;
            dataGridViewUsers.ReadOnly = true;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.FromArgb(255, 255, 241);
                btn.ForeColor = Color.FromArgb(233, 179, 251);
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            btnLogout.BackColor = Color.FromArgb(111, 0, 255);
        }

        private void LoadUsers()
        {
            var users = UserData.LoadUsers();
            dataGridViewUsers.DataSource = users;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new UserEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var users = UserData.LoadUsers();
                    users.Add(form.UserData);
                    UserData.SaveUsers(users);
                    LoadUsers();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var selectedUser = (UserData)dataGridViewUsers.SelectedRows[0].DataBoundItem;
                using (var form = new UserEditForm(selectedUser))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var users = UserData.LoadUsers();
                        var userToUpdate = users.FirstOrDefault(u => u.Username == selectedUser.Username);
                        if (userToUpdate != null)
                        {
                            userToUpdate.Username = form.UserData.Username;
                            if (!string.IsNullOrEmpty(form.UserData.Password))
                            {
                                userToUpdate.Password = form.UserData.Password;
                            }
                            userToUpdate.Role = form.UserData.Role;
                        }
                        UserData.SaveUsers(users);
                        LoadUsers();
                    }
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var selectedUser = (UserData)dataGridViewUsers.SelectedRows[0].DataBoundItem;
                if (selectedUser.IsAdmin)
                {
                    MessageBox.Show("Não é possível remover o utilizador administrador.", "Ação Proibida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Tem a certeza que deseja remover o utilizador {selectedUser.Username}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var users = UserData.LoadUsers();
                    users.RemoveAll(u => u.Username == selectedUser.Username);
                    UserData.SaveUsers(users);
                    LoadUsers();
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested?.Invoke(this, EventArgs.Empty);
        }

        // Método para disparar evento de gestão de livros
        private void btnBookManagement_Click(object sender, EventArgs e)
        {
            BookManagementRequested?.Invoke(this, EventArgs.Empty);
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void AdminUserManagementControl_Load(object sender, EventArgs e)
        {

        }

        private void AddBookManagementButton()
        {
            var btnBookManagement = new Button
            {
                Text = "📚 Gerir Produtos",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(200, 400), // Ajuste conforme necessário
                BackColor = Color.FromArgb(59, 2, 112),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBookManagement.FlatAppearance.BorderSize = 0;
            btnBookManagement.Click += btnBookManagement_Click;
            
            this.Controls.Add(btnBookManagement);
        }
    }
}