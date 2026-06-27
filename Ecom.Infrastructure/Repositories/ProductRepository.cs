using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
using Ecom.Core.Interfaces;
using Ecom.Core.Services;
using Ecom.Infrastructure.Data;
using Ecom.Infrastructure.Repositories.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly AppDbContext context;
        private readonly IMapper mapper;
        private readonly IImageManagmentService imageManagmentService;
        public ProductRepository(AppDbContext context, IMapper mapper, IImageManagmentService imageManagmentService) : base(context)
        {
            this.mapper = mapper;
            this.context = context;
            this.imageManagmentService = imageManagmentService;
        }

        public async Task<bool> AddAsync(AddProductDto productDto)
        {
            if (productDto == null)
            {
                return false;
            }
            var product=mapper.Map<Product>(productDto);
            context.Products.Add(product);
            context.SaveChanges();
            var imagePath =await imageManagmentService.AddImageAsync(productDto.Photo, productDto.Name);
            var photo = imagePath.Select(path => new Photo
            {
                ImageName = path,
                ProductId=product.Id

            }).ToList();
            await context.AddRangeAsync(photo);
            await context.SaveChangesAsync();
            return true;
            
        }

      

        public async Task<bool> UpdateAsync(UpdateProductDto updateProductDto)
        {
            if (updateProductDto == null)
            {
                return false;
            }
            var FindProduct=await context.Products
                .Include(m=>m.Category)
                .Include(m=>m.Photos)
                .FirstOrDefaultAsync(m=>m.Id==updateProductDto.Id);
          
             mapper.Map(updateProductDto, FindProduct);
            var FindPhoto=await context.Photos.Where(m=>m.ProductId == updateProductDto.Id).ToListAsync();
            if (FindPhoto==null) 
                return false;
            foreach (var item in FindPhoto)
            {
                imageManagmentService.DeleteImageAsync(item.ImageName);

            }
            context.Photos.RemoveRange(FindPhoto);
            var imagePath = await imageManagmentService.AddImageAsync(updateProductDto.Photo, updateProductDto.Name);
            var photo = imagePath.Select(path => new Photo
            {
                ImageName = path,
                ProductId =updateProductDto.Id,

            }).ToList();
            await context.AddRangeAsync(photo);
            await context.SaveChangesAsync();
            return true;

        }
        public async Task DeleteAsync(Product product)
        {
           var photo=await context.Photos.Where(m=>m.ProductId==product.Id).ToListAsync();
            foreach (var item in photo)
            {
                imageManagmentService.DeleteImageAsync($"{item.ImageName}");
            }
            context.Products.RemoveRange(product);
            await context.SaveChangesAsync();
        }
    }
}
