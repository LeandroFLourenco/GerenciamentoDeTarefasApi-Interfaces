using Aplicattion.Repository;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicattion.CasoDeUso
{
    public class ObterTarefaPorIdUseCase : IUseCase<ObterTarefaPorIdInput, ObterTarefaPorIdOutput>
    {
        private readonly ITarefaRepository _tarefaRepository;

        public ObterTarefaPorIdUseCase(ITarefaRepository tarefaRepository)
        {
            _tarefaRepository = tarefaRepository;
        }

        public async Task<ObterTarefaPorIdOutput> ExecuteAsync(ObterTarefaPorIdInput obterTarefaInput, CancellationToken cancellationToken = default)
        {
            var tarefa = await _tarefaRepository.ObterTarefaPorIdAsync(obterTarefaInput.IdTarefa, cancellationToken);
            return new ObterTarefaPorIdOutput(tarefa.Id, tarefa.Descricao);
        }

    }

    public record ObterTarefaPorIdInput(int IdTarefa);

    public record ObterTarefaPorIdOutput(int IdTarefa, string Descricao);


}
