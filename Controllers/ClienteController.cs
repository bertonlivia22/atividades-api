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
    public class ClienteController : ControllerBase
    {
        private readonly List<Cliente> clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Nome = "Emily" },
            new Cliente { Id = 2, Nome = "Livia" }
        };

        [HttpGet("ListarTodos")]
        public ActionResult<IEnumerable<Cliente>> ListarTodos()
        {
            var cliente = clientes.ToList();
            return Ok(cliente);
        }
    }
}