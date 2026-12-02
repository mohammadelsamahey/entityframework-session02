using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace G_ASP_NET_76_EF2.Models
{
    //full name, an email address, and a home address that includes a street, city, country,
    //and postal code,
    public class Attendee
    {
        [Key]
        public int AttendeeId { get; set; }
        [MaxLength(150)]
        [Required]
        public string FullName { get; set; }
        [MaxLength(200)]
        [Required]
        public string EmailAddress { get; set; }
         [NotMapped]
        public HomeAdress FullAdress { get; set; }
        public Badge Badge { get; set; }

    }
}
