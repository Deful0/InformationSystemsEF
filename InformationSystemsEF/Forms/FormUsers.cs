using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormUsers : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;

        public FormUsers()
        {
            InitializeComponent();
            _context = new InformationSystemsEF.MyEF.ApplicationContext();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем пользователей с их ролями и VIP статусом
            var users = _context.Users
                .Include(u => u.Role)
                .Include(u => u.VipUser)
                .Include(u => u.Rents)
                .ToList();
            userBindingSource.DataSource = users;
        }

        private void userBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            var currentUser = userBindingSource.Current as User;
            if (currentUser != null)
            {
                // Отображаем аренды выбранного пользователя
                rentBindingSource.DataSource = currentUser.Rents.ToList();

                // Обновляем информацию о VIP статусе
                if (currentUser.VipUser != null)
                {
                    lblVipStatus.Text = $"VIP статус: Карта №{currentUser.VipUser.VipCardNumber}, Скидка {currentUser.VipUser.DiscountPercent}%";
                    btnMakeVip.Enabled = false;
                    btnRemoveVip.Enabled = true;
                }
                else
                {
                    lblVipStatus.Text = "VIP статус: нет";
                    btnMakeVip.Enabled = true;
                    btnRemoveVip.Enabled = false;
                }
            }
            else
            {
                rentBindingSource.DataSource = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new FormUserEdit(_context))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var editForm = new FormUserEdit(_context, user.Id))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (user.Rents != null && user.Rents.Any())
            {
                MessageBox.Show("Нельзя удалить пользователя, у которого есть аренда книг!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пользователя '{user.Name}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (user.VipUser != null)
                    _context.VipUsers.Remove(user.VipUser);

                _context.Users.Remove(user);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void btnMakeVip_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var vipForm = new FormVipEdit(_context, user))
            {
                if (vipForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnRemoveVip_Click(object sender, EventArgs e)
        {
            var user = userBindingSource.Current as User;
            if (user == null || user.VipUser == null) return;

            if (MessageBox.Show($"Снять VIP статус с пользователя '{user.Name}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _context.VipUsers.Remove(user.VipUser);
                user.VipUser = null;
                _context.SaveChanges();
                LoadData();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _context?.Dispose();
        }
    }
}