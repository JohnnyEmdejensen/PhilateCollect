using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class PublicationCountryCategoryLinkRepository
    {
        public delegate void PublicationCountryCategoryLinkEventHandler(object sender, PublicationCountryCategoryLinkEventArgs e);
        public event PublicationCountryCategoryLinkEventHandler? PublicationCountryCategoryLinkCreated;
        public event PublicationCountryCategoryLinkEventHandler? PublicationCountryCategoryLinkUpdated;
        public event PublicationCountryCategoryLinkEventHandler? PublicationCountryCategoryLinkDeleted;

        Data.ApiContext _context;
        public PublicationCountryCategoryLinkRepository()
        {
            Data.ApiContextFactory factory = new Data.ApiContextFactory();
            _context = factory.CreateDbContext(null);
        }

        public Entity.PublicationCountryCategoryLink? Get(long Id)
        {
            return _context.PublicationCountryCategoryLinks.FirstOrDefault(x => x.Id == Id && !x.IsDeleted);
        }

        public List<Entity.PublicationCountryCategoryLink>? GetAll()
        {
            return _context.PublicationCountryCategoryLinks.Where(x => !x.IsDeleted).ToList();
        }
        public Entity.PublicationCountryCategoryLink? Create(Entity.PublicationCountryCategoryLink? Source)
        {
            if (Source == null) return null;
            _context.PublicationCountryCategoryLinks.Add(Source);
            _context.SaveChanges();
            PublicationCountryCategoryLinkCreated?.Invoke(this, new PublicationCountryCategoryLinkEventArgs(Source));
            return Source;
        }
        public Entity.PublicationCountryCategoryLink? Update(Entity.PublicationCountryCategoryLink? Source)
        {
            if (Source == null) return null;
            var record = Get(Source.Id);
            if (record == null) return null;
            record.PublicationCountryId = Source.PublicationCountryId;  
            record.CategoryId = Source.CategoryId;
            _context.SaveChanges();
            PublicationCountryCategoryLinkUpdated?.Invoke(this, new PublicationCountryCategoryLinkEventArgs(record));
            return record;
        }
        public Entity.PublicationCountryCategoryLink? Delete(long Id)
        {
            var record = Get(Id);
            if (record == null) return null;
            record.IsDeleted = true;
            _context.SaveChanges();
            PublicationCountryCategoryLinkDeleted?.Invoke(this, new PublicationCountryCategoryLinkEventArgs(record));
            return record;
        }
    }
    public class PublicationCountryCategoryLinkEventArgs
    {
        public Entity.PublicationCountryCategoryLink PublicationCountryCategoryLink { get; private set; }
        public PublicationCountryCategoryLinkEventArgs(Entity.PublicationCountryCategoryLink publicationCountryCategoryLink)
        {
            PublicationCountryCategoryLink = publicationCountryCategoryLink;
        }   
    }
}
