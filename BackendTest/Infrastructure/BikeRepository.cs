using BackendTest.Model;

namespace BackendTest.Infrastructure
{
    public class BikeRepository : IBikeRepository
    {
        private readonly ConnectionContext _context = new ConnectionContext();
        public void Add(Bike bike)
        {
            _context.Bikes.Add(bike);  
            _context.SaveChanges(); 
        }

        public List<Bike> Get()
        {
            return _context.Bikes.ToList();
        }
        public async Task<Bike?> FindAsync(int id)
        {
            return await _context.Bikes.FindAsync(id); 
        }
        public void Update(Bike bike)
        {
            _context.Bikes.Update(bike);
            _context.SaveChanges();
        }
    }
}
