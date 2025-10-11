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
    public class BookCoverConfiguration : IEntityTypeConfiguration<BookCover>
    {
        public void Configure(EntityTypeBuilder<BookCover> builder)
        {
            builder.Property(c => c.Url).IsRequired().HasMaxLength(2000);

            builder.HasOne(c => c.Book)
                .WithMany(b => b.Covers)
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

