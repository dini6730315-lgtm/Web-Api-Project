using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DTOs
{

    public record ProductDTO(int Id, string ProductName, string CategoryName, decimal Price, string Description);
    public record ProductPageResponseDTO(List<ProductDTO> Items, int TotalCount);



}
