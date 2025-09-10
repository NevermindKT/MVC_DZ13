using MVC_BLOG2.Models;

namespace MVC_BLOG2.ViewModels
{
    public class ContentViewModel
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Publication> Publications { get; set; }
    }
}
