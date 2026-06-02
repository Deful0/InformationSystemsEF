using System;

namespace InformationSystemsEF.MyEF.Entities
{
    public class Rent
    {
        public int RentId { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Внешние ключи
        public int UserId { get; set; }
        public int BookId { get; set; }
        public int WorkerId { get; set; }

        // Навигационные свойства
        public virtual User User { get; set; } = null!;
        public virtual Book Book { get; set; } = null!;
        public virtual Worker Worker { get; set; } = null!;

        // Вычисляемые свойства для отображения в DataGridView
        public string UserName => User?.Name ?? "";
        public string BookName => Book?.BookName ?? "";
        public string WorkerName => Worker?.Name ?? "";
    }
}