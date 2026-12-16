using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        public void Create(T entity)
        {
            using AppDbContext context = new AppDbContext();
            context.Set<T>().Add(entity);
            context.SaveChanges();
        }

        public void Update(T entity)
        {
            using AppDbContext context = new AppDbContext();
            context.Set<T>().Update(entity);
            context.SaveChanges();
        }

        public void Delete(T entity)
        {
            using AppDbContext context = new AppDbContext();
            context.Set<T>().Remove(entity);
            context.SaveChanges();
        }

        public T? GetById(int id)
        {
            using AppDbContext context = new AppDbContext();
            return context.Set<T>().FirstOrDefault(x => x.Id == id);
        }

        public List<T> GetAll()
        {
            using AppDbContext context = new AppDbContext();
            return context.Set<T>().ToList();
        }
    }
}