using Aplicattion.CasoDeUso;
using Aplicattion.Repository;
using Aplicattion.UseCase;
using Microsoft.AspNetCore.Mvc;


// Controller -> caso de uso -> repositório para listar tarefas ativas -> banco de dados
namespace APIGerenciamentoTarefas.Controllers
{
    [ApiController]
    [Route("api/tarefas")]
    public class TarefaController : ControllerBase
    {
        IUseCase<CriarTarefaInput, CriarTarefaOutput> criarTarefaUseCase;

        IUseCase<ListarAtivasUseCaseInput, ListarAtivasUseCaseOutput> listarTarefaAtivaUseCase;

        IUseCase<ExcluirTarefaInput, ExcluirTarefaOutput> excluirTarefaUseCase;



        public TarefaController(IUseCase<CriarTarefaInput, CriarTarefaOutput> criarTarefaUseCase, IUseCase<ListarAtivasUseCaseInput, ListarAtivasUseCaseOutput> listarTarefaAtivaUseCase)
        {
            this.criarTarefaUseCase = criarTarefaUseCase;
            this.listarTarefaAtivaUseCase = listarTarefaAtivaUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarTarefaInput input)
        {
            try
            {
                var criarTarefa = await this.criarTarefaUseCase.ExecuteAsync(input);
                return StatusCode(201,criarTarefa);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListarAtivas()
        {
            try
            {
                var listarAtivas = await this.listarTarefaAtivaUseCase.ExecuteAsync(new ListarAtivasUseCaseInput());
                return StatusCode(200, listarAtivas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Excluir([FromRoute] int id)
        {
            try
            {
                var excluirTarefa = await this.excluirTarefaUseCase.ExecuteAsync(new ExcluirTarefaInput(id));
                return StatusCode(200, excluirTarefa);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
