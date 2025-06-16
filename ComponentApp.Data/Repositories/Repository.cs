using ComponentApp.Data.Context;
using ComponentApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ComponentAppDbContext _context;

        public Repository(ComponentAppDbContext context)
        {
            _context = context;   
        }
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            Save();
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);   
            Save();
        }

        public IQueryable<T> GetAll()
        {
            return _context.Set<T>().AsQueryable();  // ToList() kullanmadan IQueryable döndürüyoruz
        }

        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            Save();
        }
        public IQueryable<T> GetAllIncluding(params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> query = _context.Set<T>();

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return query;
        }
    }
}
