using System;
using System.Linq;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormWorkers : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;

        public FormWorkers()
        {
            InitializeComponent();
            _context = new InformationSystemsEF.MyEF.ApplicationContext();
            LoadData();
        }

        private void LoadData()
        {
            var workers = _context.Workers.ToList();
            workerBindingSource.DataSource = workers;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new FormWorkerEdit(_context))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var worker = workerBindingSource.Current as Worker;
            if (worker == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var editForm = new FormWorkerEdit(_context, worker.Id))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var worker = workerBindingSource.Current as Worker;
            if (worker == null)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Удалить сотрудника '{worker.Name}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _context.Workers.Remove(worker);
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