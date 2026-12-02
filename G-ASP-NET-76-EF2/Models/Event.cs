using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_ASP_NET_76_EF2.Models
{
    //Every event
    //carries a title, a detailedDescription, a startDate, an optional end date, and a maximumNumberOfAttendees allowed.
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public string DetailedDescription { get; set; }
        public int MaximumNumberOfAttendees { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

    }
}
