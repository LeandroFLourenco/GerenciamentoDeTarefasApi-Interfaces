using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicattion.Repository
{
    public interface ITarefaRepository
    {
        public void Inserir(Tarefa tarefa);

        public Task<Tarefa> ObterTarefaPorIdAsync(int idTarefa, CancellationToken cancellationToken = default);

        public Task<List<Tarefa>> listarTarefasAtivas(CancellationToken cancellationToken = default);
    }
}
