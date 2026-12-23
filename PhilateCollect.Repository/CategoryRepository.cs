using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class CategoryRepository
    {
        public delegate void CategoryEventHandler(object sender, CategoryEventArgs e);
        public event CategoryEventHandler? CategoryCreated;
        public event CategoryEventHandler? CategoryUpdated;
        public event CategoryEventHandler? CategoryDeleted;
        Data.ApiContext _context;
        public CategoryRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }

        public Entity.Category? Get(long Id)
        {
            return _context.Categories.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Category>? GetAll()
        {
            return _context.Categories.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Category? Create(Entity.Category? Source)
        {
            if (Source == null) return null;
            _context.Categories.Add(Source);
            _context.SaveChanges();
            CategoryCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Category? Update(Entity.Category? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            CategoryUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Category? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            CategoryDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class CategoryEventArgs : EventArgs
    {
        public Entity.Category Category { get; private set; }
        public CategoryEventArgs(Entity.Category category)
        {
            Category = category;
        }
    }
}
