using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormRents : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;

        public FormRents()
        {
            InitializeComponent();
            _context = new InformationSystemsEF.MyEF.ApplicationContext();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем аренды вместе с пользователями, книгами и сотрудниками
            var rents = _context.Rents
                .Include(r => r.User)
                .Include(r => r.Book)
                .Include(r => r.Worker)
                .ToList();
            rentBindingSource.DataSource = rents;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new FormRentEdit(_context))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var rent = rentBindingSource.Current as Rent;
            if (rent == null)
            {
                MessageBox.Show("Выберите запись аренды", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var editForm = new FormRentEdit(_context, rent.RentId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var rent = rentBindingSource.Current as Rent;
            if (rent == null)
            {
                MessageBox.Show("Выберите запись аренды", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить запись аренды №{rent.RentId}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _context.Rents.Remove(rent);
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