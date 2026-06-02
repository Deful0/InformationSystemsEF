using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using InformationSystemsEF.MyEF;
using InformationSystemsEF.MyEF.Entities;

namespace InformationSystemsEF.Forms
{
    public partial class FormBooks : Form
    {
        InformationSystemsEF.MyEF.ApplicationContext _context;

        public FormBooks()
        {
            InitializeComponent();
            _context = new InformationSystemsEF.MyEF.ApplicationContext();
            LoadData();

            // Подписываемся на событие после загрузки данных
            bookBindingSource.CurrentChanged += bookBindingSource_CurrentChanged;
        }

        private void LoadData()
        {
            // Загружаем книги вместе с авторами
            var books = _context.Books.Include(b => b.Authors).ToList();
            bookBindingSource.DataSource = books;

            // Если есть книги, показываем авторов первой
            if (books.Any())
            {
                var firstBook = books.First();
                authorBindingSource.DataSource = firstBook.Authors.ToList();
            }
        }

        private void bookBindingSource_CurrentChanged(object? sender, EventArgs? e)
        {
            var currentBook = bookBindingSource.Current as Book;
            if (currentBook != null)
            {
                // Важно: currentBook.Authors УЖЕ загружен благодаря Include в LoadData()
                authorBindingSource.DataSource = currentBook.Authors.ToList();
                authorBindingSource.ResetBindings(false);
            }
            else
            {
                authorBindingSource.DataSource = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new FormBookEdit(_context))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var book = bookBindingSource.Current as Book;
            if (book == null)
            {
                MessageBox.Show("Выберите книгу", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var editForm = new FormBookEdit(_context, book.BookId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var book = bookBindingSource.Current as Book;
            if (book == null)
            {
                MessageBox.Show("Выберите книгу", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Удалить книгу '{book.BookName}'?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _context.Books.Remove(book);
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