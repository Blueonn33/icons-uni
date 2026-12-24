namespace icons_uni.Core.DTO.Icons.Response
{
    public class GetTop3IconsResponseData
    {
        public IEnumerable<GetIconTop3ResponseData> Top3Icons { get; set; } = new List<GetIconTop3ResponseData>();
    }
}
