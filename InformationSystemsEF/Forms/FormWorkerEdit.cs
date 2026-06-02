using System;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormWorkerEdit : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        private int _workerId;
        private Worker _worker;

        public FormWorkerEdit(InformationSystemsEF.MyEF.ApplicationContext context, int workerId = 0)
        {
            InitializeComponent();
            _context = context;
            _workerId = workerId;
            if (_workerId > 0)
                LoadWorker();
            else
                _worker = new Worker { RegistrationDate = DateTime.Now };
        }

        private void LoadWorker()
        {
            _worker = _context.Workers.Find(_workerId);
            if (_worker == null)
            {
                MessageBox.Show("Сотрудник не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            txtName.Text = _worker.Name;
            txtEmail.Text = _worker.Email;
            txtPhone.Text = _worker.Phone;
            txtPosition.Text = _worker.Position;
            dtpRegistration.Value = _worker.RegistrationDate;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите ФИО сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _worker.Name = txtName.Text;
            _worker.Email = txtEmail.Text;
            _worker.Phone = txtPhone.Text;
            _worker.Position = txtPosition.Text;
            _worker.RegistrationDate = dtpRegistration.Value;

            if (_workerId == 0)
                _context.Workers.Add(_worker);
            else
                _context.Workers.Update(_worker);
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