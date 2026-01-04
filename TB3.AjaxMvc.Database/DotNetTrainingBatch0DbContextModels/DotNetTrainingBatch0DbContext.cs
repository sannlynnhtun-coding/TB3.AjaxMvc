using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TB3.AjaxMvc.Database.DotNetTrainingBatch0DbContextModels;

public partial class DotNetTrainingBatch0DbContext : DbContext
{
    public DotNetTrainingBatch0DbContext()
    {
    }

    public DotNetTrainingBatch0DbContext(DbContextOptions<DotNetTrainingBatch0DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblBlog> TblBlogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblBlog>(entity =>
        {
            entity.HasKey(e => e.BlogId);

            entity.ToTable("Tbl_Blog");

            entity.Property(e => e.BlogAuthor)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.BlogContent).IsUnicode(false);
            entity.Property(e => e.BlogTitle)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
