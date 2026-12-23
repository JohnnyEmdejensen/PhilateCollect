using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class PublicationCountryRepository
    {
        public delegate void PublicationCountryEventHandler(object sender, PublicationCountryEventArgs e);
        public event PublicationCountryEventHandler? PublicationCountryCreated;
        public event PublicationCountryEventHandler? PublicationCountryUpdated;
        public event PublicationCountryEventHandler? PublicationCountryDeleted;
        Data.ApiContext _context;
        public PublicationCountryRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }

        public Entity.PublicationCountry? Get(long Id)
        {
            return _context.Publicationcountries.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.PublicationCountry>? GetAll()
        {
            return _context.Publicationcountries.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.PublicationCountry? Create(Entity.PublicationCountry? Source)
        {
            if (Source == null) return null;
            _context.Publicationcountries.Add(Source);
            _context.SaveChanges();
            PublicationCountryCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.PublicationCountry? Update(Entity.PublicationCountry? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.OnlineUrl = Source.OnlineUrl;
            record.CountryId = Source.CountryId;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            PublicationCountryUpdated?.Invoke(this, new(record));

            return record;
        }
        public Entity.PublicationCountry? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            PublicationCountryDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class PublicationCountryEventArgs : EventArgs
    {
        public Entity.PublicationCountry PublicationCountry { get; private set; }
        public PublicationCountryEventArgs(Entity.PublicationCountry publicationcountry)
        {
            PublicationCountry = publicationcountry;
        }
    }
}
