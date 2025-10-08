using POS_DataAccess.Models;
using POS_DataAccess.Repositories;
using POS_DataAccess.Tables;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Application.Services
{
    public class ViewProduct : IViewProductService
    {
        readonly AddproductRepository repository;
        public ViewProduct(AddproductRepository addproductRepository)
        {
            repository = addproductRepository;  
        }

        public Task<IEnumerable<PosModel>> GetProductData() 
        {
            return repository.GetProducts();
        }

        public IEnumerable<PosModel> LoadData()
        {
            return repository.LoadData();
        }

        public ViewProduct()
        {
            repository = new AddproductRepository();
        }
    }
}
