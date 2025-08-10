using InTechHubApiTask.Models;

namespace InTechHubApiTask.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductModel>> GetAll();
        Task<ProductModel> GetById(int id);
        Task<int> Add(ProductModel product);
        Task<int> Update(ProductModel product);
        Task<int> Delete(int id);
    }
}
