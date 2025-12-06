using Sabo_Gabriel_Lab2REMAKE.Models; // Inlocuieste cu namespace-ul tau corect

namespace Sabo_Gabriel_Lab2REMAKE.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
