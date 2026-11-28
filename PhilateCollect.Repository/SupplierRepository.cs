using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class SupplierRepository
    {
        public delegate void SupplierEventHandler(object sender, SupplierEventArgs e);
        public event SupplierEventHandler? SupplierCreated;
        public event SupplierEventHandler? SupplierUpdated;
        public event SupplierEventHandler? SupplierDeleted;
        private Data.ApiContext _context;
        public SupplierRepository()
        {
            Data.ApiContextFactory factory = new();
            _context = factory.CreateDbContext(null);
        }
        public Entity.Supplier? Get(long Id)
        {
            return _context.Suppliers.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.Supplier>? GetAll()
        {
            return _context.Suppliers.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.Supplier? Create(Entity.Supplier? Source)
        {
            if (Source == null) return null;
            _context.Suppliers.Add(Source);
            _context.SaveChanges();
            SupplierCreated?.Invoke(this, new(Source));
            return Source;
        }
        public Entity.Supplier? Update(Entity.Supplier? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.Address = Source.Address;
            record.City = Source.City;
            record.CountryId = Source.CountryId;
            record.Name = Source.Name;
            record.Zipcode = Source.Zipcode;
            _context.SaveChanges();
            SupplierUpdated?.Invoke(this, new(record));
            return record;
        }
        public Entity.Supplier? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            SupplierDeleted?.Invoke(this, new(record));
            return record;
        }
    }
    public class SupplierEventArgs : EventArgs
    {
        public Entity.Supplier Supplier { get; private set; }
        public SupplierEventArgs(Entity.Supplier supplier)
        {
            Supplier = supplier;
        }
    }
}
