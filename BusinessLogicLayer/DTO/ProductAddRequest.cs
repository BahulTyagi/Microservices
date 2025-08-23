using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.DTO;

public record ProductAddRequest (string ProductName, CategoryOptions Category, decimal UnitPrice, int QuantityInStock)
{
    public ProductAddRequest(): this(default, default, default, default)
    {

    }
}