using G_ASP_NET_76_EF2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_ASP_NET_76_EF2.Configrations
{
    public class EventConfigration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasOne(b=>b.Organizer).WithMany(b=>b.Events).HasForeignKey(b=>b.OrganizerId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
