using InTechHubApiTask.Interfaces;
using InTechHubApiTask.Models;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace InTechHubTechTask.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _config;


        public ProductRepository(IConfiguration config)
        {
            _config = config.GetConnectionString("DefaultConnection") ?? throw new Exception("Error on Connection string!");
        }

        public async Task<List<ProductModel>> GetAll()
        {
            var products = new List<ProductModel>();

            using (var conn = new SqlConnection(_config))
            {
                await conn.OpenAsync();

                var query = "SELECT Id ,Name, Price, Quantity FROM Products;";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var product = new ProductModel
                        {
                            Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                            Price = reader["Price"] == DBNull.Value ? 0 : Convert.ToInt64(reader["Price"]),
                            Quantity = reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                        };

                        products.Add(product);
                    }
                }
            }

            return products;
        }


        public async Task<ProductModel> GetById(int id)
        {
            ProductModel product = new ProductModel();
            using (var conn = new SqlConnection(_config))
            {
                await conn.OpenAsync();
                var query = @"SELECT * FROM Products WHERE Id = @Id;";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var read = await reader.ReadAsync();
                        if (read)
                        {

                            product.Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]);
                            product.Name = reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString();
                            product.Price = reader["Price"] == DBNull.Value ? 0 : Convert.ToDouble(reader["Price"]);
                            product.Quantity = reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]);

                        }

                    }
                    ;
                }
                ;
                return product;
            }
        }

        public async Task<int> Add(ProductModel product)
        {
            using (var conn = new SqlConnection(_config))
            {
                await conn.OpenAsync();
                var query = @"INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                    return await cmd.ExecuteNonQueryAsync();
                }
                ;
            }
        }

        public async Task<int> Update(ProductModel product)
        {
            using (var conn = new SqlConnection(_config))
            {
               await conn.OpenAsync();
                var query = "UPDATE Products SET Name=@Name, Price=@Price, Quantity=@Quantity WHERE Id=@Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
            ;
        }

        public async Task<int> Delete(int id)
        {
            using (var conn = new SqlConnection(_config))
            {
                await conn.OpenAsync();
                var query = "DELETE FROM Products WHERE Id=@Id";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                return await cmd.ExecuteNonQueryAsync();
            }
            ;
        }
    }
}
