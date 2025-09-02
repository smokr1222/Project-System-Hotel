using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Model
{
    public class Rooms
    {
        [Key]
        public int id { get; set; }
        public int number_rooms { get; set; }
        public string type_room { get; set; }
        public int prise_room { get; set; }
        public int size_room { get; set; }
        public int number_floor { get; set; }
        public string stetes { get; set; }
        

    }
}
