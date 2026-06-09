using BlogUygulama.Models.Entities;

namespace BlogUygulama.Services
{
    public interface IGenericService<T> where T : BaseEntity, IBase
    {
        List<T> GetAll(bool ignore = false);
        T GetById(int id, bool ignore = false);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id, bool softDelete = true);        

    }
}





















//using BlogUygulama.Models.Entities;

//namespace BlogUygulama.Services
//{
//    public interface IGenericService<T> where T : BaseEntity,IBase
//    {
//        List<T> GetAll(bool ignore=false);
//        T GetById(int id, bool ignore = false);
//        void Add(T entity);
//        void Update(T entity);
//        void Delete(int id,bool softDelete=true);



//    }
//}
