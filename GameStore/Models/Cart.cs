namespace GameStore.Models
{
    public class Cart
    {
        
        public List<OrderLine> Selections { get; set; } = new List<OrderLine>();

        public Cart AddItem(Product p, int quantity)
        {
            OrderLine orderLine = Selections.FirstOrDefault(e => e.ProductId == p.Id);
            if (orderLine != null)
            {
                orderLine.Quantity += quantity;
            }
            else
            {
                Selections.Add(new OrderLine
                {
                    ProductId = p.Id,
                    Product = p,
                    Quantity = quantity
                });
            }
            return this;
        }

        public Cart RemoveItem(int productId)
        {
            Selections.RemoveAll(e => e.ProductId == productId);
            return this;
        }

        public void Clear() => Selections.Clear();
    }
}
