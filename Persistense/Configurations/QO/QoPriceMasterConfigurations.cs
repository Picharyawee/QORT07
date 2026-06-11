using Domain.Entities.QO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Persistence.Configurations.QO
{
    public class QoPriceMasterConfigurations : IEntityTypeConfiguration<QoPriceMaster>
    {
        public void Configure(EntityTypeBuilder<QoPriceMaster> builder)
        {
            builder.ToTable("qo_price_master");

            builder.HasKey(e => e.PlId);

            builder.Property(e => e.PlId).HasColumnName("pl_id").ValueGeneratedOnAdd();
            builder.Property(e => e.OuCode).HasColumnName("ou_code").HasMaxLength(50).IsRequired();
            builder.Property(e => e.PlCode).HasColumnName("pl_code").HasMaxLength(50).IsRequired();
            
            builder.Property(e => e.PriceListName).HasColumnName("price_list_name").HasColumnType("jsonb");

            builder.Property(e => e.CurrencyCode).HasColumnName("curr_code").HasMaxLength(10);
            builder.Property(e => e.VatType).HasColumnName("vat_type").HasMaxLength(1);
            builder.Property(e => e.StartDate).HasColumnName("start_date");
            builder.Property(e => e.EndDate).HasColumnName("end_date");
            builder.Property(e => e.RevNo).HasColumnName("rev_no");
            builder.Property(e => e.RevDate).HasColumnName("rev_date");
            builder.Property(e => e.IsMaxRev).HasColumnName("is_max_rev");
            builder.Property(e => e.CustomerCondition).HasColumnName("customer_cond").HasMaxLength(10);
            builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(1);
            builder.Property(e => e.Remarks).HasColumnName("remark");
            builder.Property(e => e.CancelRemarks).HasColumnName("cancel_remark");
            
            builder.Property(e => e.ConfirmBy).HasColumnName("confirm_by").HasMaxLength(50);
            builder.Property(e => e.ConfirmDate).HasColumnName("confirm_date");

            builder.HasMany(e => e.Details).WithOne().HasForeignKey(d => d.PlId).OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.Customers).WithOne().HasForeignKey(c => c.PlId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}