using System;
using System.Collections.Generic;

namespace ECommerceApp.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<CartItem> Items { get; set; }
    }
}
