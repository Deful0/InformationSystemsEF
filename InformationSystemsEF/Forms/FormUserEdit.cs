using System;
using System.Linq;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormUserEdit : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        private int _userId;
        private User _user;

        public FormUserEdit(InformationSystemsEF.MyEF.ApplicationContext context, int userId = 0)
        {
            InitializeComponent();
            _context = context;
            _userId = userId;

            // Загружаем роли для выпадающего списка
            LoadRoles();

            if (_userId > 0)
                LoadUser();
            else
                CreateNewUser();
        }

        private void LoadRoles()
        {
            var roles = _context.Roles.ToList();
            roleBindingSource.DataSource = roles;
        }

        private void LoadUser()
        {
            _user = _context.Users.Find(_userId);
            if (_user == null)
            {
                MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtName.Text = _user.Name;
            txtEmail.Text = _user.Email;
            txtPhone.Text = _user.Phone;
            dtpRegistration.Value = _user.RegistrationDate;
            txtLogin.Text = _user.Login;
            txtPassword.Text = _user.Password;
            numAge.Value = _user.Age;

            // Выбираем роль в комбобоксе
            if (_user.RoleId > 0)
                cmbRole.SelectedValue = _user.RoleId;
        }

        private void CreateNewUser()
        {
            _user = new User
            {
                RegistrationDate = DateTime.Now,
                RoleId = 1 // ID роли по умолчанию (например, "Пользователь")
            };

            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            dtpRegistration.Value = DateTime.Now;
            txtLogin.Text = "";
            txtPassword.Text = "";
            numAge.Value = 18;

            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите ФИО пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Заполняем данные пользователя
            _user.Name = txtName.Text;
            _user.Email = txtEmail.Text;
            _user.Phone = txtPhone.Text;
            _user.RegistrationDate = dtpRegistration.Value;
            _user.Login = txtLogin.Text;
            _user.Password = txtPassword.Text;
            _user.Age = (int)numAge.Value;
            _user.RoleId = (int)cmbRole.SelectedValue;

            // Сохраняем
            if (_userId == 0)
                _context.Users.Add(_user);
            else
                _context.Users.Update(_user);

            _context.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}