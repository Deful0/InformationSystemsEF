using System.Collections.Generic;

namespace InformationSystemsEF.MyEF.Entities
{
    public class Worker : Person
    {
        public string Position { get; set; } = string.Empty;
        public virtual ICollection<Rent> Rents { get; set; } = new List<Rent>();
    }
}