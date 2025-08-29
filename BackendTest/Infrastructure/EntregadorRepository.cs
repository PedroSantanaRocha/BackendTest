using BackendTest.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BackendTest.Model
{
    public class EntregadorRepository : IEntregadorRepository
    {
        private readonly ConnectionContext _context;

        public EntregadorRepository(ConnectionContext context)
        {
            _context = context;
        }

        public void Add(Entregador entregador)
        {
            _context.Entregadores.Add(entregador);
            _context.SaveChanges();
        }

        public void Update(Entregador entregador)
        {
            _context.Entregadores.Update(entregador);
            _context.SaveChanges();
        }

        public List<Entregador> Get()
        {
            return _context.Entregadores.ToList();
        }
    }
}
