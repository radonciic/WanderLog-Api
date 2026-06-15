using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wonderlog.Core.Models.Repository
{
    public interface IUnitOfWork
    {
        ITripRepository Trips { get; }
        Task CommitAsync();
    }
}
