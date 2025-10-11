using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChatSystem.API.Data;
using LiveChatSystem.API.Models;
using LiveChatSystem.Domain.Interfaces;

namespace LiveChatSystem.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ChatDbContext _context;
        private IRepository<User>? _users;
        private IRepository<Message>? _messages;

        public UnitOfWork(ChatDbContext context)
        {
            _context = context;
        }

        public IRepository<User> Users =>
            _users ??= new Repository<User>(_context);

        public IRepository<Message> Messages =>
            _messages ??= new Repository<Message>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
