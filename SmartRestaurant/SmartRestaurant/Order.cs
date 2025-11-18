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

        private readonly List<IOrderItem> items = new List<IOrderItem>();
        public IReadOnlyList<IOrderItem> Items => items;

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
            items.Add(item);

            Console.WriteLine($"Додано позицію: {(item is MenuItem m ? m.Name : "Item")}");
        }

        public decimal GetTotal()
        {
            return items.Sum(i => i.Price);
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"> Змінено статус: {Status}");
        }
    }
}