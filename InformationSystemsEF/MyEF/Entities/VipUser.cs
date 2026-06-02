using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InformationSystemsEF.MyEF.Entities
{
    public class VipUser
    {
        [Key, ForeignKey("User")]
        public int UserId { get; set; }
        public string VipCardNumber { get; set; } = string.Empty;
        public int DiscountPercent { get; set; } = 5;

        public virtual User User { get; set; } = null!;
    }
}