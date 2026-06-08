namespace CheeziousSystem
{
    public class CartItem
    {
        private string itemName;
        private int quantity;
        private int price;

        public CartItem(string name, int qty, int price)
        {
            this.itemName = name;
            this.quantity = qty;
            this.price = price;
        }

       
        public string GetItemName() 
        {
            return itemName; 
        }
        public int GetQuantity()
        {
            return quantity;
        }
        public int GetPrice() 
        {
            return price; 
        }
        public void SetQuantity(int qty)
        {
            quantity = qty; 
        }
    }
}
