using CosmosCrudDemo.Models;
using CosmosCrudDemo.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CosmosCrudDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController(CarRepository repository) : ControllerBase
    {
        private readonly CarRepository _repository = repository;

        [HttpPost]
        public async Task<IActionResult> Create(Car car)
        {
            var created = await _repository.CreateAsync(car);
            return Ok(created);
        }

        [HttpGet("{id}/{make}")]
        public async Task<IActionResult> Get(string id, string make)
        {
            var car = await _repository.GetAsync(id, make);
            if (car == null) return NotFound();
            return Ok(car);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Car car)
        {
            var updated = await _repository.UpdateAsync(car);
            return Ok(updated);
        }

        [HttpDelete("{id}/{make}")]
        public async Task<IActionResult> Delete(string id, string make)
        {
            await _repository.DeleteAsync(id, make);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cars = await _repository.GetAllAsync();
            return Ok(cars);
        }
    }
}
