namespace Blog.Models.Pages
{
    public class QueryOptions
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? OrderPropertyName { get; set; }
        public string OrderName
        {
            get
            {
                return OrderPropertyName switch
                {
                    "Title" => "Назва",
                    "TotalViews" => "Перегляди",
                    "CreatedAt" => "Дата публікації",
                    null or "" => "Не вибрано",
                    _ => OrderPropertyName
                };
            }
        }

        public bool DescendingOrder { get; set; }
        public string SearchPropertyName { get; set; } = "Title";
        public string? SearchTerm { get; set; }
    }
}
