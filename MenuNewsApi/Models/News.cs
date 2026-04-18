namespace MenuNewsApi.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public List<Menu> Menus { get; set; } = new(); // n-n
    }
}
