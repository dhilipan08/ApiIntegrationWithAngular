namespace APIProject.Interface
{
    public interface IAutomobile<T,R> where T:class
    {
        Task<IEnumerable<T>> Getall();
        Task<T> GetBy(R Coloum);
        Task<T> Add(T entity);  
        Task<T> Put (int id,T entity);
        Task<T> Delete(int id);
    }
}
    