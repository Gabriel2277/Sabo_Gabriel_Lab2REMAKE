using Sabo_Gabriel_Lab2REMAKE.Models; // Asigura-te ca namespace-ul e corect

namespace Sabo_Gabriel_Lab2REMAKE.ViewModels // sau namespace-ul tau
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}