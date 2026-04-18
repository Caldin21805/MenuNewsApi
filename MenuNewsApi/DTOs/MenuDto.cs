namespace MenuNewsApi.DTOs
{
    public class MenuCreateUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public List<int> NewsIds { get; set; } = new();
    }
}
