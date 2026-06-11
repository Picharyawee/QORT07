using Domain.Entities.QO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations.QO
{
    public class QoPriceDetailConfigurations : IEntityTypeConfiguration<QoPriceDetail>
    {
        public void Configure(EntityTypeBuilder<QoPriceDetail> builder)
        {
            builder.ToTable("qo_price_detail");

            builder.HasKey(e => e.PlDetailId);

            builder.Property(e => e.PlDetailId).HasColumnName("pl_detail_id").ValueGeneratedOnAdd(); // bigint (รันอัตโนมัติ)

            builder.Property(e => e.PlId).HasColumnName("pl_id").IsRequired();

            builder.Property(e => e.ItemId).HasColumnName("item_id").IsRequired();

            builder.Property(e => e.ExfacPrice).HasColumnName("exfac_price").HasColumnType("numeric(18,4)").IsRequired();

            builder.Property(e => e.NewPrice).HasColumnName("new_price").HasColumnType("numeric(18,4)");

            builder.Property(e => e.RevisionFlag).HasColumnName("revision_flag").HasMaxLength(1).IsRequired(); // N, E, D, A

            builder.Property(e => e.LineStatus).HasColumnName("line_status").HasMaxLength(1).IsRequired(); // N, W, C
        }
    }
}