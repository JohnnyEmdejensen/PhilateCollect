using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class CountryRepository
    {
        public delegate void CountryEventHandler(object sender, CountryEventArgs e);
        public event CountryEventHandler? CountryCreated;
        public event CountryEventHandler? CountryUpdated;
        public event CountryEventHandler? CountryDeleted;
        Data.ApiContext _context;
        public CountryRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Country? Get(long Id)
        {
            return _context.Countries.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Country>? GetAll()
        {
            return _context.Countries.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Country? Create(Entity.Country? Source)
        {
            if (Source == null) return null;
            _context.Countries.Add(Source);
            _context.SaveChanges();
            CountryCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Country? Update(Entity.Country? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.ContinentId = Source.ContinentId;
            record.IsoCode = Source.IsoCode;
            record.Name = Source.Name;
            record.Number = Source.Number;
            record.FlagImage = Source.FlagImage;
            _context.SaveChanges();
            CountryUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Country? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            CountryDeleted?.Invoke(this, new(record));
            return record;
        }
    }

    public class CountryEventArgs : EventArgs
    {
        public Entity.Country Country { get; private set; }
        public CountryEventArgs(Entity.Country country)
        {
            Country = country;
        }
    }
}
