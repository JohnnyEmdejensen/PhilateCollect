using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class ContinentRepository
    {
        public delegate void ContinentEventHandler(object sender, ContinentEventArgs e);
        public event ContinentEventHandler? ContinentCreated;
        public event ContinentEventHandler? ContinentUpdated;
        public event ContinentEventHandler? ContinentDeleted;
        Data.ApiContext _context;
        public ContinentRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }

        public Entity.Continent? Get(long Id)
        {
            return _context.Continents.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Continent>? GetAll()
        {
            return _context.Continents.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Continent? Create(Entity.Continent? Source)
        {
            if (Source == null) return null;
            _context.Add(Source);
            _context.SaveChanges();
            ContinentCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Continent? Update(Entity.Continent? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            ContinentUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Continent? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            ContinentDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class ContinentEventArgs : EventArgs
    {
        public Entity.Continent Continent { get; private set; }
        public ContinentEventArgs(Entity.Continent continent)
        {
            Continent = continent;
        }
    }
}
