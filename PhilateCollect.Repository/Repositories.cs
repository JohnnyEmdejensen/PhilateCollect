using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Repository
{
    public class Repositories
    {
        public Repositories()
        {
            ContinentRepository = new();
            CountryRepository = new();
            PublicationCountryRepository = new();
            CatalogRepository = new();
            CategoryRepository = new();
            ClasssRepository = new();
            CoinRepository = new();
            ColorRepository = new();
            ConditionRepository = new();
            ImperforationRepository = new();
            LocationRepository = new();
            StampRepository = new();
            StampImageRepository = new();
            StockRepository = new();
            SupplierRepository = new();
            SupplierDealRepository = new();
            TopicRepository = new();
            TypeRepository = new();
            PublicationCountryCategoryLinkRepository = new();
            PublicationCountryCoinLinkRepository = new();
        }

        public ContinentRepository ContinentRepository { get; private set; }
        public CountryRepository CountryRepository { get; private set; }
        public PublicationCountryRepository PublicationCountryRepository { get; private set; }
        public CatalogRepository CatalogRepository { get; private set; }
        public CategoryRepository CategoryRepository { get; private set; }
        public ClasssRepository ClasssRepository { get; private set; }
        public CoinRepository CoinRepository { get; private set; }
        public ColorRepository ColorRepository { get; private set; }
        public ConditionRepository ConditionRepository { get; private set; }
        public ImperforationRepository ImperforationRepository { get; private set; }
        public LocationRepository LocationRepository { get; private set; }
        public StampRepository StampRepository { get; private set; }
        public StampImageRepository StampImageRepository { get; private set; }
        public StockRepository StockRepository { get; private set; }
        public SupplierRepository SupplierRepository { get; private set; }
        public SupplierDealRepository SupplierDealRepository { get; private set; }
        public TopicRepository TopicRepository { get; private set; }
        public TypeRepository TypeRepository { get; private set; }
        public PublicationCountryCategoryLinkRepository PublicationCountryCategoryLinkRepository { get; private set; }
        public PublicationCountryCoinLinkRepository PublicationCountryCoinLinkRepository { get; private set; }
    }
}
