using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Farm.Models.Identity;

namespace Farm.Models
{
    [Table("Profiles")]
    public class Profile
    {
        public int Id { get; set; }
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public string? Phone { get; set; }
    }
}