using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class SupplierDealRepository
    {
        public delegate void SupplierDealEventHandler(object sender, SupplierDealEventArgs e);
        public event SupplierDealEventHandler? SupplierDealCreated;
        public event SupplierDealEventHandler? SupplierDealUpdated;
        public event SupplierDealEventHandler? SupplierDealDeleted;
        private Data.ApiContext _context;
        public SupplierDealRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.SupplierDeals? Get(long Id)
        {
            return _context.Supplierdeals.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.SupplierDeals>? GetAll()
        {
            return _context.Supplierdeals.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.SupplierDeals? Create(Entity.SupplierDeals? Source)
        {
            if (Source == null) return null;
            _context.Supplierdeals.Add(Source);
            _context.SaveChanges();
            SupplierDealCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.SupplierDeals? Update(Entity.SupplierDeals? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Items = Source.Items;
            record.Price = Source.Price;
            record.Purchased = Source.Purchased;
            record.SupplierId = Source.SupplierId;
            record.ProductNumber = Source.ProductNumber;
            record.InvoiceNumber = Source.InvoiceNumber;
            record.OrderNumber = Source.OrderNumber;
            record.Description = Source.Description;
            record.IsVisible = Source.IsVisible;
            _context.SaveChanges();
            SupplierDealUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.SupplierDeals? delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = false;
            _context.SaveChanges();
            SupplierDealDeleted?.Invoke(this, new(record));
            return record;
        }
    }

    public class SupplierDealEventArgs : EventArgs
    {
        public Entity.SupplierDeals SupplierDeal { get; private set; }
        public SupplierDealEventArgs(Entity.SupplierDeals supplierdeal)
        {
            SupplierDeal = supplierdeal;
        }
    }
}
