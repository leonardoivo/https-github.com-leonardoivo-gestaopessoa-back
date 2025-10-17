using AutoMapper;
using ApiDeTeste2.Aplication.DTO;
using ApiDeTeste2.Aplication.Interfaces;
using ApiDeTeste2.Domain.Entities;
using ApiDeTeste2.Infrastructure;
using ApiDeTeste2.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
  
namespace ApiDeTeste2.Aplication
{
    public class ManterPessoaService
    {
        readonly ILogger<ManterPessoaService> _logger;
        readonly IMapper _mapper;
        readonly IManterPessoaRepository _manterPessoa;

        public ManterPessoaService(IManterPessoaRepository manterPessoa)
        {
            _manterPessoa = manterPessoa;
        }
        

       public Task AdicionarPessoa(PessoaDTO pessoa)
        {
            await _manterPessoa.AdicionarPessoa(_mapper.Map<pessoa>);
        }

        public Task AtualizarPessoa(PessoaDTO pessoa)
        {
            await _manterPessoa.AtualizarPessoa(_mapper.Map<pessoa>);
        }   
        public Task<PessoaDTO> ObterPessoaPorId(int pessoaId)
        {
            var pessoa = await _manterPessoa.ObterPessoaPorId(pessoaId);
			return _mapper.Map<PessoaDTO>(pessoa);
        }
        
        public Task<IEnumerable<PessoaDTO>>  ObterTodasPessoas()
        {
			var pessoas = await _manterPessoa.ObterTodasPessoas();
			return _mapper.Map<IEnumerable<PessoaDTO>>(pessoas);        
        }
    }
}