using Aplicattion.CasoDeUso;
using Aplicattion.Repository;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicattion.UseCase
{
    public class ListarAtivasUseCase : IUseCase<ListarAtivasUseCaseInput, ListarAtivasUseCaseOutput>
    {
        private readonly ITarefaRepository _tarefaRepository;

        public ListarAtivasUseCase(ITarefaRepository tarefaRepository)
        {
            _tarefaRepository = tarefaRepository;
        }

        public async Task<ListarAtivasUseCaseOutput> ExecuteAsync(ListarAtivasUseCaseInput input, CancellationToken cancellationToken = default)
        {
            var tarefaAtiva = await _tarefaRepository.listarTarefasAtivas();

            if(tarefaAtiva != null)
            {
                var output = new ListarAtivasUseCaseOutput(tarefaAtiva);
                return output;
            }
            else
            {
                throw new Exception("Não foi possível listar as tarefas ativas.");
            }
        }
    }

    public record ListarAtivasUseCaseInput();

    public record ListarAtivasUseCaseOutput(List<Tarefa> tarefasAtivas);
}
