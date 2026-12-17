using Aplicattion.Repository;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repository
{
    public class TarefaRepository : ITarefaRepository
    {
        public void Inserir(Tarefa tarefa)
        {
            throw new NotImplementedException();
        }

        public Task<Tarefa> ObterTarefaPorIdAsync(int idTarefa, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<List<Tarefa>> listarTarefasAtivas(CancellationToken cancellationToken = default)
        {
            List<Tarefa> tarefasAtivas = new List<Tarefa>
            {
                new Tarefa { Id = 1, Titulo = "Tarefa 1", Descricao = "Descrição da Tarefa 1", DataDeCriacao = DateTime.Now, Status = 1, DataDeConclusao = DateTime.Now },
                new Tarefa { Id = 2, Titulo = "Tarefa 2", Descricao = "Descrição da Tarefa 2", DataDeCriacao = DateTime.Now, Status = 1, DataDeConclusao = null },
                new Tarefa { Id = 3, Titulo = "Tarefa 3", Descricao = "Descrição da Tarefa 3", DataDeCriacao = DateTime.Now, Status = 1, DataDeConclusao = null }
            };

            var tarefasFiltradas = tarefasAtivas.Where(t => t.Status == 1 && t.DataDeConclusao == null).ToList();


            return Task.FromResult(tarefasFiltradas);
        }
    }
}

