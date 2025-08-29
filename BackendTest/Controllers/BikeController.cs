using BackendTest.Model;
using BackendTest.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BikeController : ControllerBase
    {
        private readonly IBikeRepository _bikeRepository;

        public BikeController(IBikeRepository bikeRepository)
        {
            _bikeRepository = bikeRepository;
        }

        [HttpPost]
        public IActionResult Add(BikeViewModel bikeViewModel)
        {
            var bike = new Bike(bikeViewModel.Id, bikeViewModel.License, bikeViewModel.Model, bikeViewModel.Year);
            _bikeRepository.Add(bike);

            return Ok();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var bikes = _bikeRepository.Get();  

            return Ok(bikes);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLicense(int id, [FromBody] string newLicense)
        {
            var bike = await _bikeRepository.FindAsync(id);

            if (bike == null)
            {
                return BadRequest(new { message = "Dados inválidos" });
            }

            bike.License = newLicense;      
            _bikeRepository.Update(bike);     

            return Ok(new { message = "Placa atualizada com sucesso", bike });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Bike>> GetBike(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new { message = "Request mal formada" });
            }

            var bike = await _bikeRepository.FindAsync(id);

            if (bike == null)
            {
                return NotFound(new { message = "Moto não encontrada" }); 
            }

            return Ok(bike);
        }
    }
}
