using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChatSystem.API.Models;

namespace LiveChatSystem.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Message> Messages { get; }
        Task<int> SaveChangesAsync();
    }
}
