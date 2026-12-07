using System;
using System.Collections.Generic;
using System.Text;

namespace ESM.Application.Interfaces
{
    public interface IChatService
    {
        Task<string> GetResponseAsync(string message,CancellationToken cancellationToken);
    }
}
