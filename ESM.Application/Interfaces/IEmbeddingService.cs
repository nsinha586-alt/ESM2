using System;
using System.Collections.Generic;
using System.Text;

namespace ESM.Application.Interfaces
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateEmbeddingAsync(
            string text,
            CancellationToken cancellationToken);
    }
}
