using System;
using System.Collections.Generic;
using System.Text;
using Common.EntityFramework.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Common.EntityFramework
{
    public class TheDbContext : DbContext
    {
        public TheDbContext(DbContextOptions<TheDbContext> options)
            : base(options)
        {
        }
        public DbSet<TenantEntityModel> Tenants { get; set; }
        public DbSet<AddressEntityModel> Addresses { get; set; }
        public DbSet<UserEntityModel> Users { get; set; }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            // g__tenants
            modelBuilder.Entity<TenantEntityModel>(entity =>
            {
                entity.ToTable("g__tenants");
                entity.HasKey(e => e.Id);


            
                entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
                entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();

                entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
                entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
                entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");
            
                entity.Property(e => e.Name)                            .HasColumnName("name")                                      .HasColumnType("text")                                                                                                              .IsRequired();



                entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            });



            // t__addresses
            modelBuilder.Entity<AddressEntityModel>(entity =>
            {
                entity.ToTable("t__addresses");
                entity.HasKey(e => e.Id);


            
                entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
                entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();

                entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
                entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
                entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");
            
                entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text")                                                                                                              .IsRequired();

                entity.Property(e => e.AddressLine1)                    .HasColumnName("address_line_1")                            .HasColumnType("text");
                entity.Property(e => e.AddressLine2)                    .HasColumnName("address_line_2")                            .HasColumnType("text");
                entity.Property(e => e.City)                            .HasColumnName("city")                                      .HasColumnType("text");
                entity.Property(e => e.County)                          .HasColumnName("county")                                    .HasColumnType("text");
                entity.Property(e => e.Postcode)                        .HasColumnName("postcode")                                  .HasColumnType("text");
                entity.Property(e => e.Country)                         .HasColumnName("country")                                   .HasColumnType("text");



                entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            });



            // t__users
            modelBuilder.Entity<UserEntityModel>(entity =>
            {
                entity.ToTable("t__users");
                entity.HasKey(e => e.Id);


            
                entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
                entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();

                entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
                entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
                entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");
            
                entity.Property(e => e.EmailAddress)                    .HasColumnName("email_address")                             .HasColumnType("text")                                                                                                              .IsRequired();
                entity.Property(e => e.PasswordHash)                    .HasColumnName("password_hash")                             .HasColumnType("text")                                                                                                              .IsRequired();
                entity.Property(e => e.FullName)                        .HasColumnName("full_name")                                 .HasColumnType("text")                                                                                                              .IsRequired();



                entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
