using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class StockRepository
    {
        public delegate void StockEventHandler(object sender, StockEventArgs e);
        public event StockEventHandler? StockCreated;
        public event StockEventHandler? StockUpdated;
        public event StockEventHandler? StockDeleted;
        Data.ApiContext _context;
        public StockRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Stock? Get(long Id)
        {
            return _context.Stocks.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Stock>? GetAll()
        {
            return _context.Stocks.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Stock? Create(Entity.Stock? Source)
        {
            if (Source == null) return null;
            _context.Stocks.Add(Source);
            _context.SaveChanges();
            StockCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Stock? Update(Entity.Stock? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.ConditionId = Source.ConditionId;
            record.LocationId = Source.LocationId;
            record.Quantity = Source.Quantity;
            record.StampId = Source.StampId;
            record.SupplierDealId = Source.SupplierDealId;
            _context.SaveChanges();
            StockUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Stock? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            StockDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class StockEventArgs : EventArgs
    {
        public Entity.Stock Stock { get; set; }
        public StockEventArgs(Entity.Stock stock)
        {
            Stock = stock;
        }
    }
}
