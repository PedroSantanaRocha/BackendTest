namespace BackendTest.Model
{
    public interface IBikeRepository 
    {
        void Add(Bike bike);

        Task<Bike?> FindAsync(int id);
        void Update(Bike bike);
        List<Bike> Get();
    }
}
