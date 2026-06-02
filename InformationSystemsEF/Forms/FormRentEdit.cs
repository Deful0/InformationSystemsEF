using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormRentEdit : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        private int _rentId;
        private Rent _rent;

        public FormRentEdit(InformationSystemsEF.MyEF.ApplicationContext context, int rentId = 0)
        {
            InitializeComponent();
            _context = context;
            _rentId = rentId;

            LoadComboBoxes();

            if (_rentId > 0)
                LoadRent();
            else
                CreateNewRent();
        }

        private void LoadComboBoxes()
        {
            // Загружаем пользователей
            var users = _context.Users.ToList();
            userBindingSource.DataSource = users;

            // Загружаем книги (только доступные или все?)
            var books = _context.Books.ToList();
            bookBindingSource.DataSource = books;

            // Загружаем сотрудников
            var workers = _context.Workers.ToList();
            workerBindingSource.DataSource = workers;
        }

        private void LoadRent()
        {
            _rent = _context.Rents
                .Include(r => r.User)
                .Include(r => r.Book)
                .Include(r => r.Worker)
                .FirstOrDefault(r => r.RentId == _rentId);

            if (_rent == null)
            {
                MessageBox.Show("Запись аренды не найдена", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtRentId.Text = _rent.RentId.ToString();
            cmbUser.SelectedValue = _rent.UserId;
            cmbBook.SelectedValue = _rent.BookId;
            cmbWorker.SelectedValue = _rent.WorkerId;
            dtpRentDate.Value = _rent.RentDate;

            if (_rent.ReturnDate.HasValue)
            {
                chkReturned.Checked = true;
                dtpReturnDate.Value = _rent.ReturnDate.Value;
                dtpReturnDate.Enabled = true;
            }
            else
            {
                chkReturned.Checked = false;
                dtpReturnDate.Enabled = false;
            }
        }

        private void CreateNewRent()
        {
            _rent = new Rent
            {
                RentDate = DateTime.Now,
                ReturnDate = null
            };
            txtRentId.Text = "(Новая)";

            // Выбираем значения по умолчанию, если есть
            if (cmbUser.Items.Count > 0) cmbUser.SelectedIndex = 0;
            if (cmbBook.Items.Count > 0) cmbBook.SelectedIndex = 0;
            if (cmbWorker.Items.Count > 0) cmbWorker.SelectedIndex = 0;
            dtpRentDate.Value = DateTime.Now;
            chkReturned.Checked = false;
            dtpReturnDate.Enabled = false;
        }

        private void chkReturned_CheckedChanged(object sender, EventArgs e)
        {
            dtpReturnDate.Enabled = chkReturned.Checked;
            if (chkReturned.Checked && dtpReturnDate.Value == dtpRentDate.Value)
            {
                dtpReturnDate.Value = DateTime.Now;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (cmbUser.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbBook.SelectedValue == null)
            {
                MessageBox.Show("Выберите книгу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbWorker.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Заполняем данные
            _rent.UserId = (int)cmbUser.SelectedValue;
            _rent.BookId = (int)cmbBook.SelectedValue;
            _rent.WorkerId = (int)cmbWorker.SelectedValue;
            _rent.RentDate = dtpRentDate.Value;

            if (chkReturned.Checked)
                _rent.ReturnDate = dtpReturnDate.Value;
            else
                _rent.ReturnDate = null;

            // Сохраняем
            if (_rentId == 0)
                _context.Rents.Add(_rent);
            else
                _context.Rents.Update(_rent);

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