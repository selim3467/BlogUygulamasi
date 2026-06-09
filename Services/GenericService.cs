using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums; // Status enum için
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BlogUygulama.Services
{
    public class GenericService<T> : IGenericService<T> where T : BaseEntity, IBase
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericService(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public void Add(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity), $"{typeof(T).Name} entity boş geçilemez!");
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(int id, bool softDelete = true)
        {
            var entity = GetById(id, true);

            if (softDelete)
            {
                entity.EntityStatus = Status.Passive; //Soft Delete passive diye düşündüm.
                entity.DeleteDate = DateTime.Now;
            }
            else
            {
                _dbSet.Remove(entity);
            }

            _context.SaveChanges();
        }

        public List<T> GetAll(bool ignore = false)
        {
            if (!ignore)
                return _dbSet.ToList();
            else
                return _dbSet.IgnoreQueryFilters().ToList();

        }

        public T GetById(int id, bool ignore = false)
        {
            T? entity = null;
            if (!ignore)
                entity = _dbSet.Find(id);
            else
                entity = _dbSet.IgnoreQueryFilters().FirstOrDefault(x => x.Id.Equals(id));

            if (entity == null)
                throw new NotImplementedException($"{typeof(T).Name} kaydı bulunamadı!");
            return entity;

        }

        public BlogPost GetByIdWithUser(int id)
        {
            return _context.BlogPosts
                .Include(bp => bp.User)
                .FirstOrDefault(bp => bp.Id == id);
        }

        public List<BlogPost> GetAllByUserAndStatus(int userId, PostStatus status)
        {
            return _context.BlogPosts
                .Where(bp => bp.UserId == userId && bp.Status == status)
                .ToList();
        }

        public List<BlogPost> GetAllWithUser()
        {
            return _context.BlogPosts
                .Include(p => p.User)
                .ToList();
        }
        public void Add(Category category)
        {
            category.EntityStatus = Status.Active; // otomatik aktif yap
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

    }
}


//using BlogUygulama.Contexts;
//using BlogUygulama.Models.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace BlogUygulama.Services
//{
//    public class GenericService<T> : IGenericService<T> where T : BaseEntity,IBase
//    {
//        private readonly AppDbContext _context;
//        private readonly DbSet<T> _dbSet;
//        public GenericService(AppDbContext context)
//        {
//            _context = context;
//            _dbSet = context.Set<T>();
//        }

//        public void Add(T entity)
//        {
//            if (entity == null)
//                throw new NotImplementedException($"{typeof(T).Name} Entity boş geçilemez!");
//            _dbSet.Add(entity);
//            _context.SaveChanges();
//        }

//        public void Delete(int id, bool softDelete = true)
//        {
//            var entity = GetById(id,true);
//            if (softDelete)
//            {
//                entity.Status = false;
//                entity.DeleteDate= DateTime.Now;
//            }
//            else
//            {
//                _dbSet.Remove(entity);
//            }                      
//            _context.SaveChanges();
//        }

//        public List<T> GetAll(bool ignore = false)
//        {
//            if(!ignore)
//                return _dbSet.ToList();
//            else
//                return _dbSet.IgnoreQueryFilters().ToList();                   

//        }

//        public T GetById(int id, bool ignore = false)
//        {
//            T? entity = null;
//            if(!ignore)
//               entity = _dbSet.Find(id);
//            else
//                entity = _dbSet.IgnoreQueryFilters().FirstOrDefault(x=>x.Id.Equals(id));

//            if (entity == null)
//                throw new NotImplementedException($"{typeof(T).Name} kaydı bulunamadı!");
//            return entity;

//        }

//        public void Update(T entity)
//        {
//            _dbSet.Update(entity);
//            _context.SaveChanges();
//        }



//    }
//}
