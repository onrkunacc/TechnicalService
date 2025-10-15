using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class ProblemAciklamaService : IProblemAciklamaService
    {
        private readonly ComponentAppDbContext _context;

        public ProblemAciklamaService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ProblemAciklama> GetAll() => _context.ProblemAciklamalari.ToList();

        public ProblemAciklama? GetById(int id) => _context.ProblemAciklamalari.Find(id);
    }
}
