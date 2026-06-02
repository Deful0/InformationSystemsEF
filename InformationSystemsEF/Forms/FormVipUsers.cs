using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormVipUsers : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;

        public FormVipUsers()
        {
            InitializeComponent();
            _context = new InformationSystemsEF.MyEF.ApplicationContext();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем VIP пользователей с их данными из User
            var vipUsers = _context.VipUsers
                .Include(v => v.User)
                .ToList();
            vipUserBindingSource.DataSource = vipUsers;
        }

        private void vipUserBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            var currentVip = vipUserBindingSource.Current as VipUser;
            if (currentVip != null && currentVip.User != null)
            {
                lblUserInfo.Text = $"Пользователь: {currentVip.User.Name}\nEmail: {currentVip.User.Email}\nТелефон: {currentVip.User.Phone}";
            }
            else
            {
                lblUserInfo.Text = "Выберите VIP пользователя";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Сначала выбираем обычного пользователя
            using (var selectForm = new FormUserSelect(_context))
            {
                if (selectForm.ShowDialog() == DialogResult.OK && selectForm.SelectedUser != null)
                {
                    var user = _context.Users.Find(selectForm.SelectedUser.Id);

                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Проверяем, не является ли уже VIP
                    var existingVip = _context.VipUsers.FirstOrDefault(v => v.UserId == user.Id);
                    if (existingVip != null)
                    {
                        MessageBox.Show($"Пользователь '{user.Name}' уже является VIP!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Открываем форму для настройки VIP
                    using (var vipForm = new FormVipEdit(_context, user))
                    {
                        if (vipForm.ShowDialog() == DialogResult.OK)
                            LoadData();
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var vip = vipUserBindingSource.Current as VipUser;
            if (vip == null)
            {
                MessageBox.Show("Выберите VIP пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var vipForm = new FormVipEdit(_context, vip.User))
            {
                if (vipForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vip = vipUserBindingSource.Current as VipUser;
            if (vip == null)
            {
                MessageBox.Show("Выберите VIP пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Снять VIP статус с пользователя'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var user = vip.User;
                user.VipUser = null;
                _context.VipUsers.Remove(vip);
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