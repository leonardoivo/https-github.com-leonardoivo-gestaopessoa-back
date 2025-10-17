using System;
using ApiDeTeste2.Domain.Entities;
namespace ApiDeTeste2.Infrastructure.Interfaces
{
    public interface IManterPessoaRepository
    {

         Task AdicionarPessoa(Pessoa pessoa);

         Task AtualizarPessoa(Pessoa pessoa);

         Task<Pessoa> ObterPessoaPorId(int pessoaId);

        Task<List<Pessoa>> ObterTodasPessoas();
    }
}