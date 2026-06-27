using AutoMapper;
using Ecom.Core.Interfaces;
using Ecom.Core.Services;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        
        private readonly AppDbContext _context;
        private readonly IMapper mapper;
        private readonly IImageManagmentService _imageManagmentService;
        public IPhotoRepository PhotoRepository { get; }

        public IProductRepository ProductRepository {  get; }

        public ICategoryRepository CategoryRepository {  get; }
        public UnitOfWork(AppDbContext context, IImageManagmentService imageManagmentService, IMapper mapper)
        {
            _context = context;
            _imageManagmentService = imageManagmentService;
            this.mapper = mapper;
            PhotoRepository = new PhotoRepository(context);
            ProductRepository = new ProductRepository(context,mapper,imageManagmentService);
            CategoryRepository = new CategoryRepository(context);
         
        }
    }
}
