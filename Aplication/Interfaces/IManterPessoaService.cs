using ApiDeTeste2.Aplication.DTO;
namespace ApiDeTeste2.Aplication.Interfaces
{
    public interface IManterPessoaService
    {
         Task AdicionarPessoa(PessoaDTO pessoa);

         Task AtualizarPessoa(PessoaDTO pessoa);

         Task<PessoaDTO> ObterPessoaPorId(int pessoaId);
        
         Task<IEnumerable<PessoaDTO>> ObterTodasPessoas();
    }
}
