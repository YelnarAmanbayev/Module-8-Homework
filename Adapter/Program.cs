using System;

namespace Adapter
{
    class Program
    {
        static void Main(string[] args)
        {
            TestService("internal", "1001", 3.2, 40);
            Console.WriteLine();

            TestService("externalA", "2002", 5.5, 70);
            Console.WriteLine();

            TestService("externalB", "ORD-77", 1.8, 25);
            Console.WriteLine();

            TestService("externalC", "ZX-900", 4.0, 120);
        }

        static void TestService(string serviceType, string orderId, double weight, double distance)
        {
            try
            {
                IInternalDeliveryService service = DeliveryServiceFactory.Create(serviceType);

                Console.WriteLine($"Тип службы: {serviceType}");
                service.DeliverOrder(orderId);
                Console.WriteLine(service.GetDeliveryStatus(orderId));
                Console.WriteLine($"Стоимость доставки: {service.CalculateDeliveryCost(weight, distance)} тг");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Factory Error] {ex.Message}");
            }
        }
    }
}