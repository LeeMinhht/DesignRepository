namespace webapi.Service
{
    /// <summary>
    /// Generic create read update delete entity 
    /// </summary>
    /// <typeparam name="E">Type of Entites</typeparam>
    /// <typeparam name="V">Type of Dto to View Entites</typeparam>
    /// <typeparam name="C">Type of Dto to Create Update Entites</typeparam>
    /// <typeparam name="T">Type of Id Entities</typeparam>
    public interface ICrudAppService<E, V, C, T>
        where E : class
        where V : class
        where C : class
    {
        Task<V> CreateAsync(C createEntity);
        Task<V> UpdateAsync(T id, C updateEntity);
        Task<bool> DeleteAsync(T key);
        Task<V> GetByIdAsync(T key);
        Task<ICollection<V>> GetAllItem();
        int GetCount();
    }
}
