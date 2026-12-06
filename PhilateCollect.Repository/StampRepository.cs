using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class StampRepository
    {
        public delegate void StampEventHandler(object sender, StampEventArgs e);
        public event StampEventHandler? StampCreated;
        public event StampEventHandler? StampUpdated;
        public event StampEventHandler? StampDeleted;
        private Data.ApiContext _context;
        public StampRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Stamp? Get(long Id)
        {
            return _context.Stamps.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Stamp>? GetAll()
        {
            return _context.Stamps.Where(x => !x.IsDeleted).ToList();
        }
        public List<Entity.Stamp>? GetStampsByCountryCategory(long PublicationCountryId, long CategoryId)
        {
            return _context.Stamps.Where(x => !x.IsDeleted && x.PublicationCountryId == PublicationCountryId && x.CategoryId == CategoryId).ToList();
        }
        public List<Entity.Stamp>? GetStampsByCountry(long PublicationCountryId)
        {
            return _context.Stamps.Where(x => !x.IsDeleted && x.PublicationCountryId == PublicationCountryId).ToList();
        }
        public Entity.Stamp? Create(Entity.Stamp? Source)
        {
            if (Source == null) return null;
            _context.Stamps.Add(Source);
            _context.SaveChanges();
            StampCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Stamp? Update(Entity.Stamp? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.CatalogId = Source.CategoryId;
            record.CategoryId = Source.CategoryId;
            record.ClassId = Source.ClassId;
            record.CoinId = Source.CoinId;
            record.ColorId = Source.ColorId;
            record.Description = Source.Description;
            record.Design = Source.Design;
            record.FaceValue = Source.FaceValue;
            record.Height = Source.Height;
            record.ImperforationHId = Source.ImperforationHId;
            record.ImperforationVId = Source.ImperforationVId;
            record.Issued = Source.Issued;
            record.Motive = Source.Motive;
            record.Number = Source.Number;
            record.NumberPrefix = Source.NumberPrefix;
            record.NumberSuffix = Source.NumberSuffix;
            record.PublicationCountryId = Source.PublicationCountryId;
            record.TopicId = Source.TopicId;
            record.TypeId = Source.TypeId;
            record.Width = Source.Width;
            _context.SaveChanges();
            StampUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Stamp? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            StampDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class StampEventArgs : EventArgs
    {
        public Entity.Stamp Stamp { get; private set; }
        public StampEventArgs(Entity.Stamp stamp)
        {
            Stamp = stamp;
        }
    }
}
