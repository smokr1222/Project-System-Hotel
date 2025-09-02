using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Model
{
    public class users
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string user_name { get; set; }
        [Required]
        public string password { get; set; }

    }
}
