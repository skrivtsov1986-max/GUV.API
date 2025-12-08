using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Intrastructure.Configuration
{
    public class LoggingConfigurationMsSql : IEntityTypeConfiguration<LogEnity>
    {
        public void Configure(EntityTypeBuilder<LogEnity> builder)
        {
            builder.ToTable("Log", "guv");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Url).HasMaxLength(512);
            builder.Property(p => p.IPAddress).HasMaxLength(64);
            builder.Property(p => p.TraceId).HasMaxLength(128);
            builder.Property(p => p.UserName).HasMaxLength(64);
            builder.Property(p => p.Level).HasMaxLength(16);


            builder.Property<DateTime>(p => p.LoggedUTC).HasDefaultValueSql("GETUTCDATE()"); //???

        }
    }

    public class LogEnity
    {
        public int Id { get; set; }
        public DateTime LoggedUTC { get; set; }
        public string? IPAddress { get; set; } = default!;
        public string Url { get; set; } = default!;

        public string Body { get; set; } = default!;
        public string TraceId { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Level { get; set; } = default!;
        public string Message { get; set; } = default!;
    }

    
}
