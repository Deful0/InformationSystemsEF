using System;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormVipEdit : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        private User _user;
        private VipUser _vipUser;

        public FormVipEdit(InformationSystemsEF.MyEF.ApplicationContext context, User user)
        {
            InitializeComponent();
            _context = context;
            _user = user;

            if (_user.VipUser != null)
            {
                _vipUser = _user.VipUser;
                txtCardNumber.Text = _vipUser.VipCardNumber;
                numDiscount.Value = _vipUser.DiscountPercent;
            }
            else
            {
                _vipUser = new VipUser { User = _user };
                txtCardNumber.Text = GenerateCardNumber();
                numDiscount.Value = 5;
            }
        }

        private string GenerateCardNumber()
        {
            return "VIP" + DateTime.Now.Ticks.ToString().Substring(0, 8);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
            {
                MessageBox.Show("Введите номер VIP карты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _vipUser.VipCardNumber = txtCardNumber.Text;
            _vipUser.DiscountPercent = (int)numDiscount.Value;
            _vipUser.User = _user;
            _user.VipUser = _vipUser;

            if (_user.VipUser == null)
                _context.VipUsers.Add(_vipUser);
            else
                _context.VipUsers.Update(_vipUser);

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