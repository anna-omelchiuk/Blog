using System.Linq.Expressions;

namespace Blog.Models.Pages
{
    public class PagedList<T> : List<T>
    {
        public PagedList(IQueryable<T> query, QueryOptions? options = null)
        {
            options ??= new QueryOptions();
            if (options.PageSize < 1) options.PageSize = 10;
            if (options.CurrentPage < 1) options.CurrentPage = 1;

            Options = options;
            PageSize = options.PageSize;

            if (!string.IsNullOrEmpty(options.SearchTerm) && PropertyType(options.SearchPropertyName) == typeof(string))
            {
                query = Search(query, options.SearchPropertyName, options.SearchTerm!);
            }

            if (PropertyType(options.OrderPropertyName) != null)
            {
                query = Order(query, options.OrderPropertyName!, options.DescendingOrder);
            }
            else if (typeof(T).GetProperty("CreatedAt") != null)
            {
                query = Order(query, "CreatedAt", true);
            }

            int queryCount = query.Count();
            TotalItems = queryCount;
            TotalPages = queryCount / PageSize;
            if (queryCount % PageSize > 0)
            {
                TotalPages += 1;
            }

            CurrentPage = Math.Min(options.CurrentPage, Math.Max(TotalPages, 1));
            options.CurrentPage = CurrentPage;

            AddRange(query.Skip((CurrentPage - 1) * PageSize).Take(PageSize));
        }

        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public int TotalItems { get; set; }
        public QueryOptions Options { get; set; }
        public string? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? ReturnUrl { get; set; }

        private static Type? PropertyType(string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName)) return null;
            Type? type = typeof(T);
            foreach (var part in propertyName.Split('.'))
            {
                type = type?.GetProperty(part)?.PropertyType;
                if (type == null) return null;
            }
            return type;
        }

        private static IQueryable<T> Search(IQueryable<T> query, string propertyName, string searchTerm)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var source = propertyName.Split('.').Aggregate((Expression)parameter, Expression.Property);
            var body = Expression.Call(source, "Contains", Type.EmptyTypes, Expression.Constant(searchTerm, typeof(string)));
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
            return query.Where(lambda);
        }

        private static IQueryable<T> Order(IQueryable<T> query, string propertyName, bool desc)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var source = propertyName.Split('.').Aggregate((Expression)parameter, Expression.Property);
            var lambda = Expression.Lambda(typeof(Func<,>).MakeGenericType(typeof(T), source.Type), source, parameter);
            return (IQueryable<T>)typeof(Queryable).GetMethods().Single(e => e.Name == (desc ? "OrderByDescending" : "OrderBy") &&
                    e.IsGenericMethodDefinition &&
                    e.GetGenericArguments().Length == 2 &&
                    e.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), source.Type)
                .Invoke(null, new object[] { query, lambda })!;
        }
    }
}
