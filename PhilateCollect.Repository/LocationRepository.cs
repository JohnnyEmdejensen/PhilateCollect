using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class LocationRepository
    {
        public delegate void LocationEventHandler(object sender, LocationEventArgs e);
        public event LocationEventHandler? LocationCreated;
        public event LocationEventHandler? LocationUpdated;
        public event LocationEventHandler? LocationDeleted;
        private Data.ApiContext _context;
        public LocationRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }

        public Entity.Location? Get(long Id)
        {
            return _context.Locations.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Location>? GetAll()
        {
            return _context.Locations.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Location? Create(Entity.Location? Source)
        {
            if (Source == null) return null;
            _context.Locations.Add(Source);
            _context.SaveChanges();
            LocationCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Location? Update(Entity.Location? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            LocationUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Location? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            LocationDeleted?.Invoke(this, new(record));
            return record;
        }

    }
    public class LocationEventArgs : EventArgs
    {
        public Entity.Location Location { get; private set; }
        public LocationEventArgs(Entity.Location location)
        {
            Location = location;
        }
    }
}
