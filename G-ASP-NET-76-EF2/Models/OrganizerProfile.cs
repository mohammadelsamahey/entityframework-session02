using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_ASP_NET_76_EF2.Models
{
    public class OrganizerProfile
    {
        public int id { get; set; }
        public string Biography { get; set; }
        public string Website { get; set; }
        public  byte[] Logo { get; set; }
        public int OrganizerId { get; set; }
        [ForeignKey(nameof(OrganizerId))] 
        public Organizer Organizer { get; set; }
    }
}
