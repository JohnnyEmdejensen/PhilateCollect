using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class CoinRepository
    {
        public delegate void CoinEventHandler(object sender, CoinEventArgs e);
        public event CoinEventHandler? CoinCreated;
        public event CoinEventHandler? CoinUpdated;
        public event CoinEventHandler? CoinDeleted;
        private Data.ApiContext _context;
        public CoinRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Coin? Get(long Id)
        {
            return _context.Coins.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Coin>? GetAll()
        {
            return _context.Coins.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Coin? Create(Entity.Coin? Source)
        {
            if (Source == null) return null;
            _context.Coins.Add(Source);
            _context.SaveChanges();
            CoinCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Coin? Update(Entity.Coin? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Key = Source.Key;
            record.Value = Source.Value;
            record.UKValue = Source.UKValue;
            record.Sort = Source.Sort;
            _context.SaveChanges();
            CoinUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Coin? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            CoinDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class CoinEventArgs : EventArgs
    {
        public Entity.Coin Coin { get; private set; }
        public CoinEventArgs(Entity.Coin coin)
        {
            Coin = coin;
        }
    }
}
