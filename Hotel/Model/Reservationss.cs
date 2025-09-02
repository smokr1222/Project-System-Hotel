using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Model
{
    public class Reservationss
    {
        [Key]
        public int Id { get; set; }
        public string name_Reservation { get; set; }
        public string type_room { get; set; }
        public string phone { get; set; }
        public string passport { get; set; }
         
        public DateTime date_Reservation { get; set; }
        public DateTime exit_date { get; set; }
        public int? number_person { get; set; }
        [ForeignKey("roomss")]
        public int roomid { get; set; }
        public Rooms roomss { get; set; } 

        public double total_price { get; set; }

    }
}
