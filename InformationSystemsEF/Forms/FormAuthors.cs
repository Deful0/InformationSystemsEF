using System;
using System.Linq;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormAuthors : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;

        public FormAuthors()
        {
            InitializeComponent();
            _context = new InformationSystemsEF.MyEF.ApplicationContext();
            LoadData();
        }

        private void LoadData()
        {
            var authors = _context.Authors.ToList();
            authorBindingSource.DataSource = authors;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new FormAuthorEdit(_context))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var author = authorBindingSource.Current as Author;
            if (author == null)
            {
                MessageBox.Show("Выберите автора", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var editForm = new FormAuthorEdit(_context, author.AuthorId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var author = authorBindingSource.Current as Author;
            if (author == null)
            {
                MessageBox.Show("Выберите автора", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Удалить автора '{author.AuthorName}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _context.Authors.Remove(author);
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