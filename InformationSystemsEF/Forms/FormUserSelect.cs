using System;
using System.Linq;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormUserSelect : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        public User SelectedUser { get; private set; }

        public FormUserSelect(InformationSystemsEF.MyEF.ApplicationContext context)
        {
            InitializeComponent();
            _context = context;
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _context.Users.ToList();
            userBindingSource.DataSource = users;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedUser = userBindingSource.Current as User;
            if (SelectedUser != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Выберите пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}