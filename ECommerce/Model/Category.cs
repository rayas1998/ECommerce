using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Model
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property for related products
        public ICollection<Product> Products { get; set; }

    }
}
