namespace E_CommerceV2.Application.Common
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? SearchValue { get; set; }
        public ProductSortingOptions Sort { get; set; }
        private const int MaxPageSize = 13;
        private const int Default = 5;
        
        public int PageIndex { get; set; } = 1;
        private int pageSize;

        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? Default : value);
            
        }

    }
}
