
using System.ComponentModel.DataAnnotations.Schema;
using Farm.Models.Identity;
using Microsoft.EntityFrameworkCore;

namespace Farm.Models
{
    [Table("Carts")]
    public class Cart
    {
        public int Id { get; set; }
        public int AttributeId { get; set; }
        public string AppUserId { get; set; }      
        public int Quantity { get; set; }
        [Comment("false=Order not placed,true=order placed")]
        public bool IsOrder { get; set; } = false;
        [Comment("0=Deactivate,1=Active")]
        public int Status { get; set; } = 1;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public Attribute? Attribute { get; set; }
        public AppUser? AppUser { get; set; }
    }
}