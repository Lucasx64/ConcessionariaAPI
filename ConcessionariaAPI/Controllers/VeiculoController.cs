using ConcessionariaAPI.Interfaces;
using ConcessionariaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConcessionariaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeiculoController : ControllerBase
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public VeiculoController(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }


        // GET -> REQUISIÇÃO (api/veiculo)

        [HttpGet]
        public IActionResult ListarTodos()
        {
            return Ok(_veiculoRepository.ListarTodos());
        }



        // POST -> VERBO DA REQUISIÇÃO

        [HttpPost]
        public IActionResult Cadastrar(Veiculo veiculo)
        {
            _veiculoRepository.Cadastrar(veiculo);
            return Created(); // 201

        }
    }
}
