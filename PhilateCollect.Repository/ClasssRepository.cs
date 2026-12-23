using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class ClasssRepository
    {
        public delegate void ClassEventHandler(object sender, ClassEventArgs e);
        public event ClassEventHandler? ClassCreated;
        public event ClassEventHandler? ClassUpdated;
        public event ClassEventHandler? ClassDeleted;
        Data.ApiContext _context;
        public ClasssRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }

        public Entity.Classs? Get(long Id)
        {
            return _context.Classes.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Classs>? GetAll()
        {
            return _context.Classes.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Classs? Create(Entity.Classs? Source)
        {
            if (Source == null) return null;
            _context.Classes.Add(Source);
            _context.SaveChanges();
            ClassCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Classs? Update(Entity.Classs? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            ClassUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Classs? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            ClassDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class ClassEventArgs : EventArgs
    {
        public Entity.Classs Classs { get; private set; }
        public ClassEventArgs(Entity.Classs classs)
        {
            Classs = classs;
        }

    }
}
