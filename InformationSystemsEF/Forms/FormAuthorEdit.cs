using System;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormAuthorEdit : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        private int _authorId;
        private Author _author;

        public FormAuthorEdit(InformationSystemsEF.MyEF.ApplicationContext context, int authorId = 0)
        {
            InitializeComponent();
            _context = context;
            _authorId = authorId;
            if (_authorId > 0)
                LoadAuthor();
            else
                _author = new Author();
        }

        private void LoadAuthor()
        {
            _author = _context.Authors.Find(_authorId);
            if (_author == null)
            {
                MessageBox.Show("Автор не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            txtAuthorName.Text = _author.AuthorName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text))
            {
                MessageBox.Show("Введите имя автора", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _author.AuthorName = txtAuthorName.Text;
            if (_authorId == 0)
                _context.Authors.Add(_author);
            else
                _context.Authors.Update(_author);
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