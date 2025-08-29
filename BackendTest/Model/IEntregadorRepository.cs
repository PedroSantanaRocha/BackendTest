namespace BackendTest.Model
{
    public interface IEntregadorRepository
    {
        void Add(Entregador entregador);

        void Update(Entregador entregador);
        List<Entregador> Get();
    }
}

