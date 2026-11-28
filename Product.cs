public class Product {
    private string _name = "Без названия";

    public string Name {
        get {
            return _name;
        }

        private set {
            if (string.IsNullOrWhiteSpace(value)) {
                _name = "Без названия";
                return;
            }

            _name = value.Trim();
        }
    }

    public int Price { get; private set; }
    public int Quantity { get; private set; }
    public int MaxQuantity { get; private set; }
    public int SoldCount { get; private set; }

    public Product(string name, int price, int quantity) {
        Name = name;

        Price = price;

        if (Price <= 0) {
            Price = 1;
        }

        MaxQuantity = quantity;

        if (MaxQuantity <= 0) {
            MaxQuantity = 100;
        }

        if (MaxQuantity > 500) {
            MaxQuantity = 500;
        }

        Quantity = quantity;

        if (Quantity < 0) {
            Quantity = 0;
        }

        if (Quantity > MaxQuantity) {
            Quantity = MaxQuantity;
        }

        SoldCount = 0;
    }

    public void Sell(int amount) {
        if (amount <= 0) {
            return;
        }

        if (amount > Quantity) {
            return;
        }

        Quantity -= amount;

        if (amount <= 2147483647 - SoldCount) {
            SoldCount += amount;
        }
    }

    public void Restock(int amount) {
        if (amount <= 0) {
            return;
        }

        int missingQuantity = MaxQuantity - Quantity;

        if (amount >= missingQuantity) {
            Quantity = MaxQuantity;
            return;
        }

        Quantity += amount;
    }

    public bool IsInStock() {
        return Quantity > 0;
    }

    public string GetInfo() {
        string status = "Нет в наличии";

        if (IsInStock()) {
            status = "В наличии";
        }

        return $"{Name}\n" +
               $"Цена: {Price}\n" +
               $"Остаток: {Quantity} из {MaxQuantity}\n" +
               $"Продано: {SoldCount}\n" +
               $"Статус: {status}";
    }
}