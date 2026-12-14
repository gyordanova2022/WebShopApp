using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShopApp.Infrastructure.Data.Domain;

namespace WebShopApp.Core.Contacts
{
    public interface IBrandService
    {
        List<Brand> GetBrands();
        Brand GetBrandById(int BrandId);
        List<Product> GetProductsByBrand(int  BrandId);
    }
}
