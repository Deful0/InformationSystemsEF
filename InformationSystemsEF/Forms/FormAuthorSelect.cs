using System;
using System.Linq;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormAuthorSelect : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        public Author SelectedAuthor { get; private set; }

        public FormAuthorSelect(InformationSystemsEF.MyEF.ApplicationContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            var authors = _context.Authors.ToList();
            authorBindingSource.DataSource = authors;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedAuthor = authorBindingSource.Current as Author;
            if (SelectedAuthor != null)
                DialogResult = DialogResult.OK;
            else
                MessageBox.Show("Выберите автора", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}