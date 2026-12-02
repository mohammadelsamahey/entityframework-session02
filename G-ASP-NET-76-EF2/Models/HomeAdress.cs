using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_ASP_NET_76_EF2.Models
{
    [ComplexType]
    public class HomeAdress
    {
        [MaxLength(100)]
        [Required]
        public string City { get; private set; }
        [MaxLength(150)]
        public string Street { get; set; }
        [Required]
        [MaxLength(100)]
        public string Country { get; set; }
        [MaxLength(20)]
        [Required]
        [Column("ZipCode")]
        public int PostalCode { get; set; }
        public string FullAddress
        {
            get
            {
                return $"{Street}, {City}, {Country}, {PostalCode}";
            }
        }

    }
}
