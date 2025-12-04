using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RestaurantSystem
{
    public class Restaurant
    {
        private readonly List<IMenuItem> _menu = new List<IMenuItem>();
        private readonly List<Order> _orders = new List<Order>();

        public void AddMenuItem(IMenuItem item)
        {
            _menu.Add(item);
        }

        public void ShowMenu()
        {
            Console.WriteLine("--- МЕНЮ РЕСТОРАНУ ---");
            int i = 1;

            foreach (var item in _menu)
            {
                Console.WriteLine($"{i}. {item.GetInfo()}");
                i++;
            }

            Console.WriteLine("-----------------------");
        }
        public Order CreateOrder(int id, int table)
        {
            var order = new Order(id, table);
            _orders.Add(order);

            Console.WriteLine($"Створено нове замовлення для столика №{table}");
            return order;
        }

        public void ShowAllOrders()
        {
            Console.WriteLine("--- УСІ ЗАМОВЛЕННЯ ---");

            foreach (var o in _orders)
            {
                Console.WriteLine(
                    $"ID: {o.Id} | Стіл: {o.TableNumber} | Статус: {o.Status} | Сума: {o.GetTotal()} грн");
            }
        }
    }
}