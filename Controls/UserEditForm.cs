using System;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra.Controls
{
    public partial class UserEditForm : Form
    {
        public UserData UserData { get; private set; }

        public UserEditForm(UserData existingUser)
        {
            InitializeComponent();
            UserData = existingUser ?? new UserData();

            if (existingUser != null)
            {
                this.Text = "Editar Utilizador";
                txtUsername.Text = UserData.Username;
                cmbRole.SelectedItem = UserData.Role ?? "User";

                if (existingUser.Username == "admin")
                {
                    txtUsername.ReadOnly = true;
                    cmbRole.Enabled = false;
                }
            }
            else
            {
                this.Text = "Adicionar Utilizador";
                cmbRole.SelectedItem = "User";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            bool isNewUser = string.IsNullOrEmpty(UserData.Username);

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("O nome de utilizador é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isNewUser && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("A senha é obrigatória para novos utilizadores.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserData.Username = txtUsername.Text;
            UserData.Role = cmbRole.SelectedItem?.ToString() ?? "User";

            if (!string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                UserData.Password = txtPassword.Text;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}