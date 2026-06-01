using AutoMapper;
using Business.Abstract;
using Data_Access.Abstract;
using Entities;
using Entities.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class ProductService : BaseService, IProductService
    {
        private readonly IRepository<Product, int> _repository;

        public ProductService(IRepository<Product, int> repository,IMapper mapper) : base(mapper)
        {
            _repository = repository;
        }

        public async Task<ProductDto> AddAsync(ProductDto product)
        {
            var dbitem=ObjectMapper.Map<ProductDto,Product>(product);
           var result= await _repository.AddAsync(dbitem);
           return ObjectMapper.Map<Product,ProductDto>(result);
        }

        public async Task DeleteAsync(int id)
        {
         await _repository.DeleteAsync(id);
           
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var result= await _repository.GetAllAsync();
            return ObjectMapper.Map<List<Product>, List<ProductDto>>(result);
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
           var result = await _repository.GetByConditionAsync(p => p.Id == id);
           return ObjectMapper.Map<Product, ProductDto>(result.FirstOrDefault());
        }

        public async Task<ProductDto> UpdateAsync(ProductDto product)
        {
            var dbitem = ObjectMapper.Map<ProductDto, Product>(product);
            var result = await _repository.UpdateAsync(dbitem);
            return ObjectMapper.Map<Product, ProductDto>(result);
        }
    }
}
