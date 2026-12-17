namespace icons_uni.Core.DTO.Icons.Response
{
    public class GetAllIconsResponseData
    {
        public IEnumerable<GetIconResponseData> Icons { get; set; } = new List<GetIconResponseData>();
    }
}
