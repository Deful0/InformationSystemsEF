using InformationSystemsEF.Forms;
using InformationSystemsEF.MyClasses;
using InformationSystemsEF.MyEF;

namespace InformationSystemsEF
{
    public partial class Form1 : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext db;
        public Form1()
        {
            if (!Aythentication.UserIsAuthorized())
                throw new Exception("Пользователь не авторизован");

            InitializeComponent();
            db = new InformationSystemsEF.MyEF.ApplicationContext();

            if (Aythentication.UserIsAdmin())
            {
                пользователиToolStripMenuItem.Visible = true;
                авторыToolStripMenuItem.Visible = true;
                сотрудникиToolStripMenuItem.Visible = true;
                книгиToolStripMenuItem.Visible = true;
                vIPПользователиToolStripMenuItem.Visible = true;
                арендаКнигToolStripMenuItem.Visible = true;
            }
        }

        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormUsers();
            form.MdiParent = this;
            form.Show();
        }

        private void авторыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormAuthors();
            form.MdiParent = this;
            form.Show();
        }

        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormWorkers();
            form.MdiParent = this;
            form.Show();
        }

        private void книгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormBooks();
            form.MdiParent = this;
            form.Show();
        }

        private void vIPПользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormVipUsers();
            form.MdiParent = this;
            form.Show();
        }

        private void арендаКнигToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormRents();
            form.MdiParent = this;
            form.Show();
        }
        // Остановка приложения
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
