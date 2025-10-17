using ApiDeTeste2.Domain.Entities;
using ApiDeTeste2.Infrastructure.Context;
using ApiDeTeste2.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiDeTeste2.Infrastructure.Repositories
{
    public class ManterPessoaRepository: IManterPessoaRepository
    {
        private readonly ApiDeTeste2DbContext _context;    
        public ManterPessoaRepository(ApiDeTeste2DbContext context, IManterPessoaRepository manterPessoa)
        {
            _context = context;
        }

        public async Task AdicionarPessoa(Pessoa pessoa)
        {
            await _context.Pessoa.AddAsync(pessoa);
        }

        public async Task AtualizarPessoa(Pessoa pessoa)
        {
            _context.Pessoa.Update(pessoa);
            await _context.SaveChangesAsync();
        }   
        public async Task<Pessoa> ObterPessoaPorId(int pessoaId)
        {
            return await _context.Pessoa.FirstOrDefaultAsync(x => x.PessoaId == pessoaId);
        }
        
        public async Task<List<Pessoa>> ObterTodasPessoas()
        {
            return await _context.Pessoa.ToListAsync();
        }


    }
}