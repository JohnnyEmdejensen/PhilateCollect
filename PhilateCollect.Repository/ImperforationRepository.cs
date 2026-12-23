using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class ImperforationRepository
    {
        public delegate void ImperforationEventHandler(object sender, ImperforationEventArgs e);
        public event ImperforationEventHandler? ImperforationCreated;
        public event ImperforationEventHandler? ImperforationUpdated;
        public event ImperforationEventHandler? ImperforationDeleted;
        private Data.ApiContext _context;
        public ImperforationRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Imperforation? Get(long Id)
        {
            return _context.Imperforations.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Imperforation>? GetAll()
        {
            return _context.Imperforations.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Imperforation? Create(Entity.Imperforation? Source)
        {
            if (Source == null) return null;
            _context.Imperforations.Add(Source);
            _context.SaveChanges();
            ImperforationCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Imperforation? Update(Entity.Imperforation? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            ImperforationUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Imperforation? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            ImperforationDeleted?.Invoke(this, new(record));
            return record;
        }

    }
    public class ImperforationEventArgs : EventArgs
    {
        public Entity.Imperforation Imperforation { get; private set; }
        public ImperforationEventArgs(Entity.Imperforation imperforation)
        {
            Imperforation = imperforation;
        }
    }
}
