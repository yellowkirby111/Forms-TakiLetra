using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Forms_TakiLetra.Models;

namespace Forms_TakiLetra
{
    public partial class Form1 : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private enum ScreenId { Main, Login, SignUp, UserCategorySelection, Books, EBooks, AudioBooks, AdminPanel, AdminBookManagement }

        private readonly Dictionary<ScreenId, UserControl> _screens = new Dictionary<ScreenId, UserControl>();
        private ScreenId? _current;

        // Declaração do painel de conteúdo usado para trocar telas
        private Panel contentPanel;

        public Form1()
        {
            InitializeComponent();
            EnsureAdminUserExists(); // Garante que o usuário admin exista

            // Remova a borda padrão (pode também ser definido no Designer)
            this.FormBorderStyle = FormBorderStyle.None;

            // Inicialize o painel de conteúdo se não estiver criado via Designer
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(contentPanel);

            // Eventos: arrastar pela barra customizada e botões
            pnlTitleBar.MouseDown += TitleBar_MouseDown;
            lblTitle.MouseDown += TitleBar_MouseDown; // arrastar também clicando no título
            flpTitleButtons.MouseDown += TitleBar_MouseDown;

            btnClose.Click += (s, e) => this.Close();
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            // Garantir que a aplicação comece na MainPage
            Navigate(ScreenId.Main);
        }

        private void EnsureAdminUserExists()
        {
            var users = UserData.LoadUsers();
            if (!users.Any(u => u.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)))
            {
                users.Add(new UserData
                {
                    Username = "admin",
                    Password = "1234", // Considere usar hashing para senhas em um aplicativo real
                    Role = "Admin" // Defina o papel como "Admin"
                });
                UserData.SaveUsers(users);
            }
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Mantido vazio porque a navegação já ocorre no construtor
        }

        private void Navigate(ScreenId screen)
        {
            if (_current == screen) return;

            var control = GetOrCreateScreen(screen);
            control.Dock = DockStyle.Fill;

            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(control);
            contentPanel.ResumeLayout();

            _current = screen;
        }

        private UserControl GetOrCreateScreen(ScreenId screen)
        {
            if (_screens.TryGetValue(screen, out var cached))
                return cached;

            UserControl created;
            switch (screen)
            {
                case ScreenId.Main:
                {
                    var main = new Controls.MainPageControl();
                    main.LoginRequested += (s, e) => Navigate(ScreenId.Login);
                    main.BooksRequested += (s, e) => Navigate(ScreenId.Books);
                    created = main;
                    break;
                }
                case ScreenId.Login:
                {
                    var login = new Controls.LoginPageControl();
                    login.LoginSucceeded += (s, e) => Navigate(ScreenId.UserCategorySelection);
                    login.AdminLoginSucceeded += (s, e) => Navigate(ScreenId.AdminPanel);
                    login.CancelRequested += (s, e) => Navigate(ScreenId.Main);
                    login.MainPageRequested += (s, e) => Navigate(ScreenId.Main);
                    login.SignUpRequested += (s, e) => Navigate(ScreenId.SignUp);
                    created = login;
                    break;
                }
                case ScreenId.SignUp:
                {
                    var sign = new Controls.SignUpPageControl();
                    sign.SignUpSucceeded += (s, e) => Navigate(ScreenId.Login);
                    sign.CancelRequested += (s, e) => Navigate(ScreenId.Login);
                    created = sign;
                    break;
                }
                case ScreenId.UserCategorySelection:
                {
                    var categorySelection = new Controls.UserCategorySelectionControl();
                    categorySelection.BooksRequested += (s, e) => Navigate(ScreenId.Books);
                    categorySelection.EBooksRequested += (s, e) => Navigate(ScreenId.EBooks);
                    categorySelection.AudioBooksRequested += (s, e) => Navigate(ScreenId.AudioBooks);
                    categorySelection.LogoutRequested += (s, e) => Navigate(ScreenId.Main);
                    created = categorySelection;
                    break;
                }
                case ScreenId.Books:
                {
                    var books = new Controls.books();
                    books.MainPageRequested += (s, e) => Navigate(ScreenId.UserCategorySelection);
                    created = books;
                    break;
                }
                case ScreenId.EBooks:
                {
                    var ebooks = new Controls.EBooksControl();
                    ebooks.BackRequested += (s, e) => Navigate(ScreenId.UserCategorySelection);
                    created = ebooks;
                    break;
                }
                case ScreenId.AudioBooks:
                {
                    var audiobooks = new Controls.AudioBooksControl();
                    audiobooks.BackRequested += (s, e) => Navigate(ScreenId.UserCategorySelection);
                    created = audiobooks;
                    break;
                }
                case ScreenId.AdminPanel:
                {
                    var admin = new Controls.AdminUserManagementControl();
                    admin.LogoutRequested += (s, e) => Navigate(ScreenId.Main);
                    admin.BookManagementRequested += (s, e) => Navigate(ScreenId.AdminBookManagement);
                    created = admin;
                    break;
                }
                case ScreenId.AdminBookManagement:
                {
                    var bookManagement = new Controls.AdminBookManagementControl();
                    bookManagement.BackRequested += (s, e) => Navigate(ScreenId.AdminPanel);
                    created = bookManagement;
                    break;
                }
                default:
                {
                    var categorySelection = new Controls.UserCategorySelectionControl();
                    categorySelection.BooksRequested += (s, e) => Navigate(ScreenId.Books);
                    categorySelection.EBooksRequested += (s, e) => Navigate(ScreenId.EBooks);
                    categorySelection.AudioBooksRequested += (s, e) => Navigate(ScreenId.AudioBooks);
                    categorySelection.LogoutRequested += (s, e) => Navigate(ScreenId.Main);
                    created = categorySelection;
                    break;
                }
            }

            _screens[screen] = created;
            return created;
        }
    }
}
