using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RestaurantSystem
{
    public class Restaurant
    {
        private readonly List<IMenuItem> menu = new List<IMenuItem>();
        private readonly List<Order> orders = new List<Order>();

        public void AddMenuItem(IMenuItem item)
        {
            menu.Add(item);
        }

        public void ShowMenu()
        {
            Console.WriteLine("--- МЕНЮ РЕСТОРАНУ ---");
            int i = 1;

            foreach (var item in menu)
            {
                Console.WriteLine($"{i}. {item.GetInfo()}");
                i++;
            }

            Console.WriteLine("-----------------------");
        }
        public Order CreateOrder(int id, int table)
        {
            var order = new Order(id, table);
            orders.Add(order);

            Console.WriteLine($"Створено нове замовлення для столика №{table}");
            return order;
        }

        public void ShowAllOrders()
        {
            Console.WriteLine("--- УСІ ЗАМОВЛЕННЯ ---");

            foreach (var o in orders)
            {
                Console.WriteLine(
                    $"ID: {o.Id} | Стіл: {o.TableNumber} | Статус: {o.Status} | Сума: {o.GetTotal()} грн");
            }
        }
    }
}