using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class ImperforationRepository
    {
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
        public Long<Entity.Imperforation>? GetAll()
        {
            return _context.Imperforations.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Imperforation? Create(Entity.Imperforation? Source)
        {
            if (Source == null) return null;
            _context.Imperforations.Add(Source);
            _context.SaveChanges();
            return Source;
        }
        public Entity.Imperforation? Update(Entity.Imperforation? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            return _context.Imperforations.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public Entity.Imperforation? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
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
