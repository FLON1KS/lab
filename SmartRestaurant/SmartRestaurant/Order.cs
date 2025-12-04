using RestaurantSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public class Order
    {
        public int Id { get; }
        public int TableNumber { get; }

        private readonly List<IOrderItem> _items = new List<IOrderItem>();
      
        public OrderStatus Status { get; private set; } = OrderStatus.New;

        public enum OrderStatus
        {
            New,
            InProgress,
            Ready,
            Paid
        }
        public Order(int id, int table)
        {
            Id = id;
            TableNumber = table;
        }
        public void AddItem(IOrderItem item)
        {
            _items.Add(item);

            if (item is MenuItem m)
                Console.WriteLine($"Додано позицію: {m.Name}");
            else
                Console.WriteLine("Додано позицію: Item");
        }

        public decimal GetTotal()
        {
            return _items.Sum(i => i.Price);
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"> Змінено статус: {Status}");
        }
    }
}