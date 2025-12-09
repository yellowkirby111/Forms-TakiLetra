using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra.Controls
{
    public partial class AdminUserManagementControl : UserControl
    {
        public event EventHandler LogoutRequested;

        public AdminUserManagementControl()
        {
            InitializeComponent();
            LoadUsers();
            ApplyStyles();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            dataGridViewUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUsers.MultiSelect = false;
            dataGridViewUsers.AllowUserToAddRows = false;
            dataGridViewUsers.ReadOnly = true;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.FromArgb(70, 130, 180);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            btnLogout.BackColor = Color.FromArgb(255, 87, 87);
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
    }
}