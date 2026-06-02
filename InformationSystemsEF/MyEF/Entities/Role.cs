using System.Collections.Generic;

namespace InformationSystemsEF.MyEF.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}