using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class TypeRepository
    {
        public delegate void TypeEventHandler(object sender, TypeEventArgs e);
        public event TypeEventHandler? TypeCreated;
        public event TypeEventHandler? TypeUpdated;
        public event TypeEventHandler? TypeDeleted;
        private Data.ApiContext _context;
        public TypeRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }

        public Entity.Tyype? Get(long Id)
        {
            return _context.Types.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Tyype>? GetAll()
        {
            return _context.Types.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Tyype? Create(Entity.Tyype? Source)
        {
            if (Source == null) return null;
            _context.Types.Add(Source);
            _context.SaveChanges();
            TypeCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Tyype? Update(Entity.Tyype? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            TypeUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Tyype? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            TypeDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class TypeEventArgs : EventArgs
    {
        public Entity.Tyype Tyype { get; private set; }
        public TypeEventArgs(Entity.Tyype tyype)
        {
            Tyype = tyype;
        }
    }
}
