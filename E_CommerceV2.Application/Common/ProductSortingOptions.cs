using System.Text.Json.Serialization;

namespace E_CommerceV2.Application.Common
{
    [JsonConverter(typeof(JsonStringEnumConverter))]

    public enum ProductSortingOptions
    {
        none = 0,
        NameAsc = 1,
        NameDesc = 2,
        PriceAsc = 3,
        PriceDesc = 4,
    }
}
