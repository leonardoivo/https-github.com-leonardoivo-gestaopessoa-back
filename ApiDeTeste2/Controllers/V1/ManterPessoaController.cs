using ApiDeTeste2.Aplication;
using ApiDeTeste2.Aplication.Services;
using ApiDeTeste2.Aplicationn.Library;
using ApiDeTeste2.Aplication.Interfaces;
using ApiDeTeste2.Domain.Dtos;
using ApiDeTeste2.Aplication.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiDeTeste2.Controllers.V1
{
    [Route(ApiRoutes.ApiDeTeste2.V1.Pessoa)]
    [ApiController]
    [Authorize]
    public class ManterPessoaController : ControllerBase
    {
        readonly IManterPessoaService _manterPessoaService;

        public ManterPessoaController(IManterPessoaService manterPessoaService)
        {
            _manterPessoaService =  manterPessoaService;      
        }

       
        [HttpPost]
        [Route("AdicionarPessoa")]
        public async Task<ActionResult> AdicionarPessoa([FromBody] PessoaDTO pessoa)
        {
            try
            {
                await _manterPessoaService.AdicionarPessoa(pessoa);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        [Route("ObterPessoaPorId/{pessoaid}")]
        public async Task<ActionResult<PessoaDTO>> ObterPessoaPorId(int pessoaid)
        {
            try
            {
                var pessoa = await _manterPessoaService.ObterPessoaPorId(pessoaid);
                return pessoa;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("AtualizarPessoa")]
        public async Task<ActionResult<PessoaDTO>> AtualizarPessoa([FromBody] PessoaDTO pessoa)
        {
            try
            {
                await _manterPessoaService.AtualizarPessoa(pessoa);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        [Route("ObterTodasPessoas")]
        public async Task<ActionResult<IEnumerable<PessoaDTO>>> ObterTodasPessoas(int cdViag)
        {
            try
            {
                var pessoas = await _manterPessoaService.ObterTodasPessoas(cdViag);
                return pessoas.ToList();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }       
    }
}