
using ApiDeTeste2.Infrastructure;
using ApiDeTeste2.Infrastructure.Interfaces;
using ApiDeTeste2.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
namespace ApiDeTeste2.IOT
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
        // Aqui você registra todos os serviços da aplicação
         
            services.AddScoped<IManterPessoaRepository, ManterPessoaRepository>();
            services.AddScoped<IManterPessoaService, ManterPessoaService>();
            return services;
        }
    }
}
