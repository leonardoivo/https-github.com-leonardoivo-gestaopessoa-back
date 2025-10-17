using ApiDeTeste2.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace ApiDeTeste2.Infrastructure.Interfaces
{
    public interface IBaseRepository<in TModel> : IDisposable where TModel : BaseModel
    {
        Task Criar(TModel model);
        Task Alterar(TModel model);
    }
}
