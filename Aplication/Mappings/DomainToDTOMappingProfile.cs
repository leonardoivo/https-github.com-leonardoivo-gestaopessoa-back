using AutoMapper;
using ApiDeTeste2.Aplication.DTO;
using ApiDeTeste2.Domain.Entities;

namespace ApiDeTeste2.Aplication.Mappings
{
	public class DomainToDTOMappingProfile : Profile
	{
		public DomainToDTOMappingProfile()
		{
			//SQL Server Mapping
			CreateMap<Pessoa, PessoaDTO>().ReverseMap();

		}
	}
}
