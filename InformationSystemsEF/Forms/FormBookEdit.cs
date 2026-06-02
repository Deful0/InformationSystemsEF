using System;
using System.Linq;
using System.Windows.Forms;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;
using Microsoft.EntityFrameworkCore;

namespace InformationSystemsEF.Forms
{
    public partial class FormBookEdit : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;
        private int _bookId;
        private Book _book;

        public FormBookEdit(InformationSystemsEF.MyEF.ApplicationContext context, int bookId = 0)
        {
            InitializeComponent();


            _context = context;
            _bookId = bookId;

            if (_bookId > 0)
                LoadBook();
            else
                CreateNewBook();

        }

        
        private void LoadBook()
        {
            // Загружаем книгу вместе с авторами
            _book = _context.Books
                .Include(b => b.Authors)
                .FirstOrDefault(b => b.BookId == _bookId);

            if (_book == null)
            {
                MessageBox.Show("Книга не найдена", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtBookName.Text = _book.BookName;
            txtIsbn.Text = _book.BookIsbn;
            numYear.Value = _book.BookYear;
            chkAvailable.Checked = _book.BookAvailable;

            // Преобразуем в список для BindingSource
            authorBindingSource.DataSource = _book.Authors.ToList();
        }

        private void CreateNewBook()
        {
            _book = new Book
            {
                BookAvailable = true,
                Authors = new List<Author>()
            };
            authorBindingSource.DataSource = _book.Authors.ToList();
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {

            using (var selectForm = new FormAuthorSelect(_context))
            {
                if (selectForm.ShowDialog() == DialogResult.OK && selectForm.SelectedAuthor != null)
                {

                    if (_book.Authors == null)
                    {
                        _book.Authors = new List<Author>();
                    }


                    if (!_book.Authors.Any(a => a.AuthorId == selectForm.SelectedAuthor.AuthorId))
                    {
                        _book.Authors.Add(selectForm.SelectedAuthor);

                        // Обновляем BindingSource
                        var authorList = _book.Authors.ToList();

                        authorBindingSource.DataSource = authorList;
                        authorBindingSource.ResetBindings(false);

                        // обновляем DataGridView
                        dgvAuthors.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("Этот автор уже добавлен", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnRemoveAuthor_Click(object sender, EventArgs e)
        {
            var author = authorBindingSource.Current as Author;
            if (author != null)
            {
                _book.Authors.Remove(author);
                // Обновляем BindingSource новым списком
                authorBindingSource.DataSource = _book.Authors.ToList();
                authorBindingSource.ResetBindings(false);
            }
            else
            {
                MessageBox.Show("Выберите автора для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookName.Text))
            {
                MessageBox.Show("Введите название книги", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _book.BookName = txtBookName.Text;
            _book.BookIsbn = txtIsbn.Text;
            _book.BookYear = (int)numYear.Value;
            _book.BookAvailable = chkAvailable.Checked;

            if (_bookId == 0)
                _context.Books.Add(_book);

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