using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class PublicationCountryCoinLinkRepository
    {
        private Data.ApiContext _context;
        public delegate void PublicationCountryCoinLinkEventHandler(object sender, PublicationCountryCoinLinkEventArgs e);
        public event PublicationCountryCoinLinkEventHandler? PublicationCountryCoinLinkCreated;
        public event PublicationCountryCoinLinkEventHandler? PublicationCountryCoinLinkUpdated;
        public event PublicationCountryCoinLinkEventHandler? PublicationCountryCoinLinkDeleted;
        public PublicationCountryCoinLinkRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }

        public Entity.PublicationCountryCoinLink? Get(long Id)
        {
            return _context.PublicationCountryCoinLinks.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }
        public List<Entity.PublicationCountryCoinLink>? GetAll()
        {
            return _context.PublicationCountryCoinLinks.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.PublicationCountryCoinLink? Create(Entity.PublicationCountryCoinLink? Source)
        {
            if (Source == null) return null;
            _context.PublicationCountryCoinLinks.Add(Source);
            _context.SaveChanges();
            PublicationCountryCoinLinkCreated?.Invoke(this, new PublicationCountryCoinLinkEventArgs(Source));
            return Source;
        }
        public Entity.PublicationCountryCoinLink? Update(Entity.PublicationCountryCoinLink? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.PublicationCountryId = Source.PublicationCountryId;
            record.CoinId = Source.CoinId;
            _context.SaveChanges();
            PublicationCountryCoinLinkUpdated?.Invoke(this, new PublicationCountryCoinLinkEventArgs(record));
            return record;
        }
        public Entity.PublicationCountryCoinLink? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            PublicationCountryCoinLinkDeleted?.Invoke(this, new PublicationCountryCoinLinkEventArgs(record));
            return record;
        }

    }
    public class PublicationCountryCoinLinkEventArgs
    {
        public Entity.PublicationCountryCoinLink PublicationCountryCoinLink { get; set; }
        public PublicationCountryCoinLinkEventArgs(Entity.PublicationCountryCoinLink publicationCountryCoinLink)
        {
            PublicationCountryCoinLink = publicationCountryCoinLink;
        }
    }
}
