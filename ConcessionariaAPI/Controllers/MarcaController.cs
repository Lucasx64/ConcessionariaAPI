using ConcessionariaAPI.Interfaces;
using ConcessionariaAPI.Models;
using ConcessionariaAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConcessionariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly IMarcaRepository _marcaRepository;

        public MarcaController(IMarcaRepository marcaRepository)
        {
            _marcaRepository = marcaRepository;
        }

        [HttpGet]
        public IActionResult ListaeTodos()
        {
            return Ok(_marcaRepository.ListarTodos());
        }


        // POST -> VERBO DA REQUISIÇÃO

        [HttpPost]
        public IActionResult Cadastrar(Marca marca)
        {
            _marcaRepository.Cadastrar(marca);
            return Created(); // 201

        }
    }
}
