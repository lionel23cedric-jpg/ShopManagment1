using AheraTaera.Domain;
using System;

namespace AheraTaera.Shared
{
    public static class EventBus
    {
       
        public static event Action<Order>? OrderPaid;

        
        public static void PublishOrderPaid(Order order)
        {
            OrderPaid?.Invoke(order);
        }
    }
}
