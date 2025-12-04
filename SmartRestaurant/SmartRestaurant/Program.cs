using System;

namespace RestaurantSystem
{
    internal class Program
    {
        static void Main()
        {
           Restaurant rest = new Restaurant();

            rest.AddMenuItem(new Dish("Борщ", 120, Dish.DishCategory.FirstCourse));
            rest.AddMenuItem(new Drink("Кава", 60, 200, false));
            rest.AddMenuItem(new Drink("Сік апельсиновий", 70, 250, false));

            rest.ShowMenu();

            Order order = rest.CreateOrder(101, 5);

            IOrderItem item1 = new Dish("Борщ", 120, Dish.DishCategory.FirstCourse);
            order.AddItem(item1);

            IOrderItem item2 = new Drink("Кава", 60, 200, false);
            order.AddItem(item2);

            Console.WriteLine($"Поточна сума: {order.GetTotal()} грн");

            order.ChangeStatus(Order.OrderStatus.InProgress);
            order.ChangeStatus(Order.OrderStatus.Ready);
            order.ChangeStatus(Order.OrderStatus.Paid);

            if (item2 is Drink drink)
            {
                Console.WriteLine($"(Downcast) Обʼєм напою: {drink.VolumeMl} мл");
            }
            rest.ShowAllOrders();
        }
    }
}
