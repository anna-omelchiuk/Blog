using Blog.Models;
using Blog.Models.Pages;

namespace Blog.ViewModels
{
    public class ContentViewModel
    {
        public IEnumerable<Category> Categories { get; set; }
        public PagedList<Publication> Publications { get; set; }
    }
}
