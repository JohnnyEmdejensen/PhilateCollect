using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class ColorRepository
    {
        public delegate void ColorEventHandler(object sender, ColorEventArgs e);
        public event ColorEventHandler? ColorCreated;
        public event ColorEventHandler? ColorUpdated;
        public event ColorEventHandler? ColorDeleted;
        private Data.ApiContext _context;
        public ColorRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }

        public Entity.Color? Get(long Id)
        {
            return _context.Colors.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Color>? GetAll()
        {
            return _context.Colors.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Color? Create(Entity.Color? Source)
        {
            if (Source == null) return null;
            _context.Colors.Add(Source);
            _context.SaveChanges();
            ColorCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Color? Update(Entity.Color? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            ColorUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Color? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = false;
            _context.SaveChanges();
            ColorDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class ColorEventArgs : EventArgs
    {
        public Entity.Color Color { get; private set; }
        public ColorEventArgs(Entity.Color color)
        {
            Color = color;
        }
    }
}
