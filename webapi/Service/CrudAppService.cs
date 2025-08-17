using AutoMapper;
using webapi.Repositories;

namespace webapi.Service
{
    /// <summary>
    /// Generic create read update delete entity 
    /// </summary>
    /// <typeparam name="E">Type of Entites</typeparam>
    /// <typeparam name="V">Type of Dto to View Entites</typeparam>
    /// <typeparam name="C">Type of Dto to Create Update Entites</typeparam>
    /// <typeparam name="T">Type of Id Entities</typeparam>
    public class CrudAppService<E, V, C, T> : ICrudAppService<E, V, C, T>
        where E : class
        where V : class
        where C : class
    {
        private readonly IGenericRepository<E> _genericRepository;
        private readonly IMapper _mapper;

        public CrudAppService(IGenericRepository<E> genericRepository,
                              IMapper mapper)
        {
            _genericRepository = genericRepository;
            _mapper = mapper;
        }
       
        /// <summary>
        /// Get all item in Table of entity
        /// </summary>
        /// <returns></returns>
        public virtual async Task<ICollection<V>> GetAllItem()
        {
            ICollection<E> entities = await _genericRepository.GetAllAsync();
            ICollection<V> viewModels = _mapper.Map<ICollection<V>>(entities);
            return viewModels;
        }

        /// <summary>
        /// create an entity
        /// </summary>
        /// <param name="createModel">create model</param>
        /// <returns></returns>
        /// 
        public virtual async Task<V> CreateAsync(C createModel)
        {
            E entity = _mapper.Map<E>(createModel);
            E createdEntity = await _genericRepository.CreateAsync(entity);
            await _genericRepository.SaveChangesAsync();
            V viewModel = _mapper.Map<V>(createdEntity);
            return viewModel;
        }

        /// <summary>
        /// Delete an Entity with id
        /// </summary>
        /// <param name="key">id of Entity</param>
        /// <returns></returns>

        public virtual async Task<bool> DeleteAsync(T TKey)
        {
            bool isDeleted = await _genericRepository.DeleteAsync<T>(TKey);
            await _genericRepository.SaveChangesAsync();
            return isDeleted;
        }



        /// <summary>
        /// Get item by id in Entity
        /// </summary>
        /// <param name="key">id of Entity</param>
        /// <returns></returns>
        public virtual async Task<V> GetByIdAsync(T TKey)
        {
            E entity = await _genericRepository.GetByIdAsync<T>(TKey);
            V viewModel = _mapper.Map<V>(entity);
            return viewModel;
        }

        public int GetCount()
        {
            var total = _genericRepository.GetCount();
            return total;
        }

        /// <summary>
        /// Update item by id and data
        /// </summary>
        /// <param name="id">id of Entity</param>
        /// <param name="updateModel">data update</param>
        /// <returns></returns>
        public virtual async Task<V> UpdateAsync(T TId, C updateModel)
        {
            //E updateEntity =_mapper.Map<E>(updateModel);   
            E updatedModel = await _genericRepository.UpdateAsync<T>(TId, updateModel);
            V viewModel = _mapper.Map<V>(updatedModel);
            return viewModel;
        }
    }
}
