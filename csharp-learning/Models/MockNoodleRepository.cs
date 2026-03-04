namespace BookStore.Models;

public class MockNoodleRepository: INoodleRepository
{
    
    private List<Noodle> _noodles;

    public MockNoodleRepository()
    {
        if (_noodles == null)
        {
            InitializeNoodle();
        }
    }

    private void InitializeNoodle()
    {
        _noodles = new List<Noodle>
        {
            new Noodle { Id = 1, Name = "test", Price = 100, ShortDesc = "shoortDesc", LongDesc = "longDesc", ImgUrl = "xxxx"},
            new Noodle {Id=2, Name = "test", Price = 100, ShortDesc = "shoortDesc", LongDesc = "longDesc", ImgUrl = "xxxx"},
            new Noodle {Id=3, Name = "test", Price = 100, ShortDesc = "shoortDesc", LongDesc = "longDesc", ImgUrl = "xxxx"},
            new Noodle {Id=4, Name = "test", Price = 100, ShortDesc = "shoortDesc", LongDesc = "longDesc", ImgUrl = "xxxx"},
            new Noodle {Id=5, Name = "test", Price = 100, ShortDesc = "shoortDesc", LongDesc = "longDesc", ImgUrl = "xxxx"},
            new Noodle {Id=6, Name = "test", Price = 100, ShortDesc = "shoortDesc", LongDesc = "longDesc", ImgUrl = "xxxx"},
        };
    }

    public IEnumerable<Noodle> GetNoodles()
    {
        return _noodles;
    }

    public Noodle GetNoodleGetById(int id)
    {
        return _noodles.FirstOrDefault(n =>n.Id == id);
    }
}