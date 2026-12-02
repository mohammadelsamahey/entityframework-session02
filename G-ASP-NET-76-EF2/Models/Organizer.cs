using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace G_ASP_NET_76_EF2.Models
{
    [Table("EventOrganizers")]
    public class Organizer
    {
        public int OrganizerId { get; set; }
        [MaxLength(100)]
        [Required]
        public string OrganizerName { get; set; }
        [MaxLength(150)]
        public string CompanyName { get; set; }
        public List<Event> Events { get; set; }
        public int OrganizerProfileId { get; set; }
        public OrganizerProfile OrganizerProfile { get; set; }
    }
}
