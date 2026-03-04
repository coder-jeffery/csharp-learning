namespace BookStore.Models;

public interface INoodleRepository
{
    IEnumerable<Noodle> GetNoodles();
    Noodle GetNoodleGetById(int id);
    
}