using ApiDeTeste2.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiDeTeste2.Infrastructure.Context;

namespace ApiDeTeste2.Infrastructure.Mappings
{
    public class PessoaMapping : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.PessoaId)
                .HasColumnName("pessoa_id");

            builder.Property(a => a.Cpf)
                .HasColumnName("cpf");

            builder.Property(a => a.Nome)
                .HasColumnName("nome");

            builder.Property(a => a.Sexo)
                .HasColumnName("sexo");

            builder.Property(a => a.DataCadastro)
                .HasColumnName("data_cadastro")
                .ValueGeneratedOnAdd();

            builder.Property(a => a.DataAtualizacao)
                .HasColumnName("data_atualizacao")
                .ValueGeneratedOnUpdate();

            builder.Property(a => a.DataDeNascimento)
                .HasColumnName("data_de_nascimento");
           
            builder.Property(a => a.Naturalidade)
                .HasColumnName("naturalidade");

            builder.Property(a => a.Email)
                .HasColumnName("email");

            builder.Property(a => a.Nacionalidade)
                .HasColumnName("nacionalidade");
      

            builder.ToTable("Pessoa");

        }
    }
}