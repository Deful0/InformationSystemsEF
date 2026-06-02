using System.Collections.Generic;

namespace InformationSystemsEF.MyEF.Entities
{
    public class User : Person
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Age { get; set; }

        // Связь с ролью
        public int RoleId { get; set; }
        public virtual Role Role { get; set; } = null!;

        // Связи библиотеки
        public virtual ICollection<Rent> Rents { get; set; } = new List<Rent>();
        public virtual VipUser? VipUser { get; set; }
    }
}