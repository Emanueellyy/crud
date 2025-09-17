using desafio1709.models.Context;
using Microsoft.AspNetCore.Mvc;
using desafio1709.models.Context;
using desafio1709.models;

namespace desafio1709
{
    
    
         [ApiController]
    [Route("api/[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly AgendaContex _context;

        public ContatoController(AgendaContex context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Contato  contato)
        {
            _context.Add(contato);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(ObterPorId), 
                new { id = contato.Id }, 
                contato 
            );
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var contato = _context.Contatos.Find(id);

            if (contato == null)
            {
                return NotFound();
            }

            return Ok(contato);
        }

        [HttpGet("obterPorNome/{nome}")]
        public IActionResult ObterPorNome(string nome)
        {
            var contato = _context.Contatos.Where(x => x.Nome.Contains(nome));

            if (contato == null)
            {
                return NotFound();
            }

            return Ok(contato);
        }

        [HttpGet("listarTodos")]
        public IActionResult ObterTodos()
        {
            var contato = _context.Contatos.ToList();

            if (contato.Count == 0)
            {
                return NotFound("Nenhum contato encontrado");
            }

            return Ok(contato);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Contato contato)
        {
            var contatoBanco = _context.Contatos.Find(id);

            if (contatoBanco == null)
            {
                return NotFound("Nenhum contato encontrado");
            }
            contatoBanco.Nome = contato.Nome;
            contatoBanco.Telefone = contato.Telefone;
            contatoBanco.Ativo = contato.Ativo;

            _context.Contatos.Update(contatoBanco);
            _context.SaveChanges();

            return Ok(contatoBanco);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var contatoBanco = _context.Contatos.Find(id);

            if (contatoBanco == null)
            {
                return NotFound("Nenhum contato encontrado");
            }

            _context.Contatos.Remove(contatoBanco);
            _context.SaveChanges();

            return NoContent();
        }
    }
    }
