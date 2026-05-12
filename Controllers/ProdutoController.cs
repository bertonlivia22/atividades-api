using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aulaflexa11._05.Models;
using Microsoft.AspNetCore.Mvc;

namespace aulaflexa11._05.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 2000.00m },
            new Produto { Id = 2, Nome = "Mouse", Preco = 50.00m }
        };

        [HttpGet("listarTodos")]
        public ActionResult<IEnumerable<Produto>> ListarTodos()
        {
            var produto = produtos.ToList();
            return Ok(produto);
        }
    }
}