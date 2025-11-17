using System;

namespace ShopChanel.Models
{
    [Serializable]
    public class CartItem
    {
        public int ProductID { get; set; }
        public string NamePro { get; set; }
        public decimal Price { get; set; }
        public string ImagePro { get; set; }
        public int Quantity { get; set; }
    }
}