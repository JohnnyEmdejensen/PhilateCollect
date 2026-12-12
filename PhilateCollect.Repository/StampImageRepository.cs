using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class StampImageRepository
    {
        public delegate void StampImageEventHandler(object sender, StampImageEventArgs e);
        public event StampImageEventHandler? StampImageCreated;
        public event StampImageEventHandler? StampImageUpdated;
        public event StampImageEventHandler? StampImageDeleted;
        Data.ApiContext _context;
        public StampImageRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.StampImage? Get(long Id)
        {
            return _context.Stampimages.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public Entity.StampImage? GetByStamp(long StampId)
        {
            return _context.Stampimages.FirstOrDefault(x => x.StampId == StampId && !x.IsDeleted);
        }
        public List<Entity.StampImage>? GetAll()
        {
            return _context.Stampimages.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.StampImage? Create(Entity.StampImage? Source)
        {
            if (Source == null) return null;
            _context.Stampimages.Add(Source);
            _context.SaveChanges();
            StampImageCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.StampImage? Update(Entity.StampImage? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.DisplayImage = Source.DisplayImage;
            record.SearchingImage = Source.SearchingImage;
            record.StampId = Source.StampId;
            _context.SaveChanges();
            StampImageUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.StampImage? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return record;
            record.IsDeleted = true;
            _context.SaveChanges();
            StampImageDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class StampImageEventArgs : EventArgs
    {
        public Entity.StampImage StampImage { get; private set; }
        public StampImageEventArgs(Entity.StampImage stampimage)
        {
            StampImage = stampimage;
        }
    }
}
