using BackendTest.Model;
using BackendTest.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EntregadorController : ControllerBase
    {
        private readonly IEntregadorRepository _entregadorRepository;

        public EntregadorController(IEntregadorRepository entregadorRepository)
        {
            _entregadorRepository = entregadorRepository;
        }

        [HttpPost]
        public IActionResult Add([FromForm] EntregadorViewModel entregadorViewModel)
        {
            if (entregadorViewModel.ImagemCnh == null)
            {
                return BadRequest("Imagem da CNH é obrigatória.");
            }

            var fileName = entregadorViewModel.ImagemCnh.FileName;
            var filePath = Path.Combine("Storage", fileName);

            using Stream fileStream = new FileStream(filePath, FileMode.Create);
            entregadorViewModel.ImagemCnh.CopyTo(fileStream);

            var entregador = new Entregador(
                entregadorViewModel.Id,
                entregadorViewModel.Nome,
                entregadorViewModel.Cnpj,
                entregadorViewModel.DataNascimento,
                entregadorViewModel.NumeroCnh,
                entregadorViewModel.TipoCnh,
                filePath
            );

            _entregadorRepository.Add(entregador);

            return Ok();
        }
    }
}

