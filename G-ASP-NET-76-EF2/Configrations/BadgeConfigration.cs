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
    public class BadgeConfigration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
        
            builder.HasOne(b => b.Attendee).WithOne(b => b.Badge).HasForeignKey<Attendee>(nameof(Badge.AttendeeId));
        }
    }
}
