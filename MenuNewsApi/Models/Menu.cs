namespace MenuNewsApi.Models
{
    public class Menu
    {
        public int Id { get; set; }
        public string Name {  get; set; } = string.Empty;

        public List<News> News { get; set; } = new(); //n - n

    }
}
