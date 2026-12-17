using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicattion.CasoDeUso
{
    public interface IUseCase<in TRequest, TResponse>
    {
        Task<TResponse> ExecuteAsync(TRequest input, CancellationToken cancellationToken = default);
    }
}
