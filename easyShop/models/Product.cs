using static System.Runtime.InteropServices.JavaScript.JSType;

namespace easyShop.models
{
    public class Product
    {
        private int productId { get; set; }
        private string? productName { get; set; }
        private double productPrice { get; set; }

        private string? productDescription { get; set; }
        private Date expireTime{ get; set; }

        private Date creaetedAt{ get; set; }

    }
}
