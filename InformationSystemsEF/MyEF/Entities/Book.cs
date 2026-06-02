using System.Collections.Generic;

namespace InformationSystemsEF.MyEF.Entities
{
    public class Book
    {
        public int BookId { get; set; }
        public string BookName { get; set; } = string.Empty;
        public string BookIsbn { get; set; } = string.Empty;
        public int BookYear { get; set; }
        public bool BookAvailable { get; set; } = true;

        public virtual ICollection<Rent> Rents { get; set; } = new List<Rent>();
        public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
    }
}