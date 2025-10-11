using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Persistence.Configurations
{
    public class BorrowTransactionConfiguration : IEntityTypeConfiguration<BorrowTransaction>
    {
        public void Configure(EntityTypeBuilder<BorrowTransaction> builder)
        {
            builder.Property(b => b.FineAmount).HasColumnType("decimal(10,2)");

            builder.HasOne(bt => bt.BookCopy)
                .WithMany(bc => bc.BorrowTransactions)
                .HasForeignKey(bt => bt.BookCopyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

