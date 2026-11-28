Product laptop = new Product("Ноутбук Lenovo", 45000, 12);
Product mouse = new Product("Мышь беспроводная", 1200, 4);
Product keyboard = new Product("Клавиатура", 3500, 30);
Product cable = new Product("USB-кабель", 300, 3);

Warehouse warehouse = new Warehouse("Центральный склад");
warehouse.Products.Add(laptop);
warehouse.Products.Add(mouse);
warehouse.Products.Add(keyboard);
warehouse.Products.Add(cable);

Console.WriteLine(warehouse.Name);
Console.WriteLine($"Позиций на складе: {warehouse.Products.Count}");

if (warehouse.Products.Count > 0) {
    Console.WriteLine($"Первый: {warehouse.Products[0].Name}");
    Console.WriteLine($"Последний: {warehouse.Products[warehouse.Products.Count - 1].Name}");
}

Console.WriteLine();
foreach (Product product in warehouse.Products) {
    Console.WriteLine(product.GetInfo());
    Console.WriteLine();
}

Product monitor = new Product("Монитор Samsung", 52000, 5);
warehouse.Products.Add(monitor);

Console.WriteLine("После добавления пятого товара");
Console.WriteLine($"Позиций на складе: {warehouse.Products.Count}");

if (warehouse.Products.Count > 0) {
    Console.WriteLine($"Последний: {warehouse.Products[warehouse.Products.Count - 1].Name}");
}

foreach (Product product in warehouse.Products) {
    Console.WriteLine($"{product.Name}: {product.Quantity} шт");
}

Console.WriteLine();

int lowStockCount = 0;
foreach (Product product in warehouse.Products) {
    if (product.Quantity <= 5) {
        lowStockCount += 1;
    }
}
Console.WriteLine($"Товаров с малым остатком (не больше 5 шт.): {lowStockCount}");

if (warehouse.Products.Count > 0) {
    Product mostExpensive = warehouse.Products[0];
    foreach (Product product in warehouse.Products) {
        if (product.Price > mostExpensive.Price) {
            mostExpensive = product;
        }
    }
    Console.WriteLine($"Самый дорогой: {mostExpensive.Name} ({mostExpensive.Price})");
}

Console.WriteLine();
Console.WriteLine("Проверка ссылок в списке");
Console.WriteLine($"Остаток мыши до продажи: {mouse.Quantity}");

mouse.Sell(3);

Console.WriteLine($"Через переменную: {mouse.Quantity}");
Console.WriteLine($"Через список: {warehouse.Products[1].Quantity}");
Console.WriteLine($"Продано через список: {warehouse.Products[1].SoldCount}");

Console.WriteLine();
Console.WriteLine("Проверка защиты методов");

mouse.Sell(-5);
Console.WriteLine($"После продажи -5: {mouse.Quantity}");

mouse.Sell(100);
Console.WriteLine($"После продажи 100: {mouse.Quantity}");

mouse.Restock(100);
Console.WriteLine($"После пополнения на 100: {mouse.Quantity} из {mouse.MaxQuantity}");

cable.Sell(3);
Console.WriteLine($"USB-кабель в наличии: {cable.IsInStock()}");