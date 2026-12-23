using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class TopicRepository
    {
        public delegate void TopicEventHandler(object sender, TopicEventArgs e);
        public event TopicEventHandler? TopicCreated;
        public event TopicEventHandler? TopicUpdated;
        public event TopicEventHandler? TopicDeleted;
        Data.ApiContext _context;
        public TopicRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Topic? Get(long Id)
        {
            return _context.Topics.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Topic>? GetAll()
        {
            return _context.Topics.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Topic? Create(Entity.Topic? Source)
        {
            if (Source == null) return null;
            _context.Topics.Add(Source);
            _context.SaveChanges();
            TopicCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Topic? Update(Entity.Topic? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            TopicUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Topic? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            TopicDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class TopicEventArgs : EventArgs
    {
        public Entity.Topic Topic { get; private set; }
        public TopicEventArgs(Entity.Topic topic)
        {
            Topic = topic;
        }
    }
}
