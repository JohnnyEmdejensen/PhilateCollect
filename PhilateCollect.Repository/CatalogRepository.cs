using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class CatalogRepository
    {
        public delegate void CatalogEventHandler(object sender, CatalogEventArgs e);
        public event CatalogEventHandler? CatalogCreated;
        public event CatalogEventHandler? CatalogUpdated;
        public event CatalogEventHandler? CatalogDeleted;

        Data.ApiContext _context;
        public CatalogRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Catalog? Get(long Id)
        {
            return _context.Catalogs.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Catalog>? GetAll()
        {
            return _context.Catalogs.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Catalog? Create(Entity.Catalog? Source)
        {
            if (Source == null) return null;
            _context.Catalogs.Add(Source);
            _context.SaveChanges();
            CatalogCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Catalog? Update(Entity.Catalog? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            CatalogUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Catalog? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            CatalogDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class CatalogEventArgs : EventArgs
    {
        public Entity.Catalog Catalog { get; private set; }
        public CatalogEventArgs(Entity.Catalog catalog)
        {
            Catalog = catalog;
        }
    }
}
