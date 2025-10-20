using Microsoft.AspNetCore.Mvc;
using CountryQuizAPI.Data;
using CountryQuizAPI.Models;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_context.Produtos.ToList());

        [HttpGet("{id}")]
        public IActionResult GetId(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null)
                return NotFound(new { message = $"Produto Com ID {id} não encontrado" });
            return Ok(produto); 
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Produto produto)
        {
            var produtoExistente = _context.Produtos.Find(id);
            if (produtoExistente == null)
                return NotFound(new { message = $"Produto com ID {id} não encontrado" });

            produtoExistente.Nome = produto.Nome;
            produtoExistente.Preco = produto.Preco;
            _context.Produtos.Update(produtoExistente);
            _context.SaveChanges();
            return Ok(produtoExistente);
        }

        [HttpPost]
        public IActionResult Post(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = produto.Id }, produto);
        }
    }
}
