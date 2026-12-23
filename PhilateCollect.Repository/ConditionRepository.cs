using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class ConditionRepository
    {
        public delegate void ConditionEventHandler(object sender, ConditionEventArgs e);
        public event ConditionEventHandler? ConditionCreated;
        public event ConditionEventHandler? ConditionUpdated;
        public event ConditionEventHandler? ConditionDeleted;
        private Data.ApiContext _context;
        public ConditionRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Condition? Get(long Id)
        {
            return _context.Conditions.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Condition>? GetAll()
        {
            return _context.Conditions.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Condition? Create(Entity.Condition? Source)
        {
            if (Source == null) return null;
            _context.Conditions.Add(Source);
            _context.SaveChanges();
            ConditionCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Condition? Update(Entity.Condition? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            ConditionUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Condition? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            ConditionDeleted?.Invoke(this, new(record));
            return record;
        }

    }
    public class ConditionEventArgs : EventArgs
    {
        public Entity.Condition Condition { get; private set; }
        public ConditionEventArgs(Entity.Condition condition)
        {
            Condition = condition;
        }
    }
}
