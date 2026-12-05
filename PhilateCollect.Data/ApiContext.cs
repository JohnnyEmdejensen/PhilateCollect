using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace PhilateCollect.Data
{
    public class ApiContext : DbContext
    {
        public ApiContext(DbContextOptions<ApiContext> options) : base(options)
        {
        }
        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries().Where(x => x.Entity.GetType().GetProperty("Created") != null))
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("Created").CurrentValue = PhilateCollect.Core.ConvertDateTimeToLong(DateTime.Now);
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property("Created").IsModified = false;
                    entry.Property("Updated").CurrentValue = PhilateCollect.Core.ConvertDateTimeToLong(DateTime.Now);
                }
            }
            return base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Entity.Continent> Continents { get; set; }
        public DbSet<Entity.Country> Countries { get; set; }
        public DbSet<Entity.PublicationCountry> Publicationcountries { get; set; }
        public DbSet<Entity.Category> Categories { get; set; }
        public DbSet<Entity.Color> Colors { get; set; }
        public DbSet<Entity.Imperforation> Imperforations { get; set; }
        public DbSet<Entity.Coin> Coins { get; set; }
        public DbSet<Entity.Catalog> Catalogs { get; set; }
        public DbSet<Entity.Topic> Topics { get; set; }
        public DbSet<Entity.Classs> Classes { get; set; }
        public DbSet<Entity.Tyype> Types { get; set; }
        public DbSet<Entity.Location> Locations { get; set; }
        public DbSet<Entity.Condition> Conditions { get; set; }
        public DbSet<Entity.Stamp> Stamps { get; set; }
        public DbSet<Entity.StampImage> Stampimages { get; set; }
        public DbSet<Entity.Stock> Stocks { get; set; }
        public DbSet<Entity.Supplier> Suppliers { get; set; }
        public DbSet<Entity.SupplierDeals> Supplierdeals { get; set; }
        public DbSet<Entity.PublicationCountryCategoryLink> PublicationCountryCategoryLinks { get; set; }
        public DbSet<Entity.PublicationCountryCoinLink> PublicationCountryCoinLinks { get; set; }


    }
}
