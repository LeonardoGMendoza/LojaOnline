using LojaOnline.Application.Commands;
using LojaOnline.Application.Queries;
using LojaOnline.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace LojaOnline.API.Controllers // ✅ Mude para LojaOnline.API.Controllers
{
    [ApiController] // ✅ ATRIBUTO OBRIGATÓRIO
    [Route("api/[controller]")] // ✅ ATRIBUTO OBRIGATÓRIO  
    public class ProdutosController : ControllerBase // ✅ Herdar de ControllerBase
    {
        private readonly IMediator _mediator;

        public ProdutosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet] // ✅ ATRIBUTO HTTP
        public async Task<IActionResult> Get([FromQuery] GetProdutosQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")] // ✅ ATRIBUTO HTTP COM PARÂMETRO
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetProdutoByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost] // ✅ ATRIBUTO HTTP
        public async Task<IActionResult> Post([FromBody] CreateProdutoCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Value }, result);
        }

        [HttpPut("{id}")] // ✅ ATRIBUTO HTTP
        public async Task<IActionResult> Put(Guid id, [FromBody] UpdateProdutoCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID do produto não corresponde.");

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")] // ✅ ATRIBUTO HTTP
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteProdutoCommand { Id = id };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}