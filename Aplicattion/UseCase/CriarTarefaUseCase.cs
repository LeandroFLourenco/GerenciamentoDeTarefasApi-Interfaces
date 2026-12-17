using Aplicattion.Repository;
using Domain;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Aplicattion.CasoDeUso
{
    public class CriarTarefaUseCase : IUseCase<CriarTarefaInput, CriarTarefaOutput>
    {
        private readonly ITarefaRepository _repo;

        public CriarTarefaUseCase(ITarefaRepository repo)
        {
            _repo = repo;
        }

        public Task<CriarTarefaOutput> ExecuteAsync(CriarTarefaInput criarTarefaInput, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(criarTarefaInput.Titulo) || criarTarefaInput.Titulo.Trim().Length < 5)
                throw new ArgumentException("O título não pode ser vazio e deve ter no mínimo 5 caracteres.");

            var obj = new Tarefa
            {
                Titulo = criarTarefaInput.Titulo.Trim(),
                Descricao = criarTarefaInput.Descricao,
                DataDeCriacao = DateTime.Now,
                DataDeConclusao = null,
                Status = Status.Pendente
            };
            
            _repo.Inserir(obj);
            return Task.FromResult(new CriarTarefaOutput(true));
        }
    }

    public record CriarTarefaInput(string Titulo, string Descricao);

    public record CriarTarefaOutput(bool resposta);



}
