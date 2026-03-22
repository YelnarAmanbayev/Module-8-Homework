using System;

namespace Adapter
{
    public interface IInternalDeliveryService
    {
        void DeliverOrder(string orderId);
        string GetDeliveryStatus(string orderId);
        decimal CalculateDeliveryCost(double weight, double distance);
    }

    public class InternalDeliveryService : IInternalDeliveryService
    {
        public void DeliverOrder(string orderId)
        {
            Console.WriteLine($"[Internal] Заказ {orderId} передан во внутреннюю службу доставки.");
        }

        public string GetDeliveryStatus(string orderId)
        {
            return $"[Internal] Статус заказа {orderId}: В пути";
        }

        public decimal CalculateDeliveryCost(double weight, double distance)
        {
            return (decimal)(weight * 100 + distance * 5);
        }
    }

    public class ExternalLogisticsServiceA
    {
        public void ShipItem(int itemId)
        {
            Console.WriteLine($"[ServiceA] Товар {itemId} отправлен.");
        }

        public string TrackShipment(int shipmentId)
        {
            return $"[ServiceA] Отправка {shipmentId}: доставляется";
        }

        public double GetPrice(int itemId, double weight, double distance)
        {
            return weight * 120 + distance * 4;
        }
    }

    public class ExternalLogisticsServiceB
    {
        public void SendPackage(string packageInfo)
        {
            Console.WriteLine($"[ServiceB] Пакет '{packageInfo}' отправлен.");
        }

        public string CheckPackageStatus(string trackingCode)
        {
            return $"[ServiceB] Код {trackingCode}: ожидает вручения";
        }

        public decimal ComputeCost(string packageInfo, double weight, double distance)
        {
            return (decimal)(200 + weight * 90 + distance * 3);
        }
    }

    public class ExternalLogisticsServiceC
    {
        public void Dispatch(string code, double mass)
        {
            Console.WriteLine($"[ServiceC] Отправление {code} массой {mass} кг оформлено.");
        }

        public string QueryStatus(string code)
        {
            return $"[ServiceC] Статус {code}: сортировка";
        }

        public decimal EstimateFee(double mass, int zone)
        {
            return (decimal)(mass * 110 + zone * 250);
        }
    }

    public class LogisticsAdapterA : IInternalDeliveryService
    {
        private readonly ExternalLogisticsServiceA _serviceA;

        public LogisticsAdapterA(ExternalLogisticsServiceA serviceA)
        {
            _serviceA = serviceA;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine("[Log] Запуск адаптера A");
                int itemId = int.Parse(orderId);
                _serviceA.ShipItem(itemId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error][AdapterA] Ошибка доставки заказа {orderId}: {ex.Message}");
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                Console.WriteLine("[Log] Получение статуса через адаптер A");
                int shipmentId = int.Parse(orderId);
                return _serviceA.TrackShipment(shipmentId);
            }
            catch (Exception ex)
            {
                return $"[Error][AdapterA] Не удалось получить статус для {orderId}: {ex.Message}";
            }
        }

        public decimal CalculateDeliveryCost(double weight, double distance)
        {
            try
            {
                Console.WriteLine("[Log] Расчет стоимости через адаптер A");
                return (decimal)_serviceA.GetPrice(0, weight, distance);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error][AdapterA] Ошибка расчета стоимости: {ex.Message}");
                return 0;
            }
        }
    }

    public class LogisticsAdapterB : IInternalDeliveryService
    {
        private readonly ExternalLogisticsServiceB _serviceB;

        public LogisticsAdapterB(ExternalLogisticsServiceB serviceB)
        {
            _serviceB = serviceB;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine("[Log] Запуск адаптера B");
                _serviceB.SendPackage(orderId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error][AdapterB] Ошибка доставки заказа {orderId}: {ex.Message}");
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                Console.WriteLine("[Log] Получение статуса через адаптер B");
                return _serviceB.CheckPackageStatus(orderId);
            }
            catch (Exception ex)
            {
                return $"[Error][AdapterB] Не удалось получить статус для {orderId}: {ex.Message}";
            }
        }

        public decimal CalculateDeliveryCost(double weight, double distance)
        {
            try
            {
                Console.WriteLine("[Log] Расчет стоимости через адаптер B");
                return _serviceB.ComputeCost("package", weight, distance);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error][AdapterB] Ошибка расчета стоимости: {ex.Message}");
                return 0;
            }
        }
    }

    public class LogisticsAdapterC : IInternalDeliveryService
    {
        private readonly ExternalLogisticsServiceC _serviceC;

        public LogisticsAdapterC(ExternalLogisticsServiceC serviceC)
        {
            _serviceC = serviceC;
        }

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine("[Log] Запуск адаптера C");
                _serviceC.Dispatch(orderId, 2.5);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error][AdapterC] Ошибка доставки заказа {orderId}: {ex.Message}");
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                Console.WriteLine("[Log] Получение статуса через адаптер C");
                return _serviceC.QueryStatus(orderId);
            }
            catch (Exception ex)
            {
                return $"[Error][AdapterC] Не удалось получить статус для {orderId}: {ex.Message}";
            }
        }

        public decimal CalculateDeliveryCost(double weight, double distance)
        {
            try
            {
                Console.WriteLine("[Log] Расчет стоимости через адаптер C");
                int zone = distance < 50 ? 1 : 2;
                return _serviceC.EstimateFee(weight, zone);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error][AdapterC] Ошибка расчета стоимости: {ex.Message}");
                return 0;
            }
        }
    }

    public static class DeliveryServiceFactory
    {
        public static IInternalDeliveryService Create(string serviceType)
        {
            switch (serviceType.ToLower())
            {
                case "internal":
                    return new InternalDeliveryService();

                case "externala":
                    return new LogisticsAdapterA(new ExternalLogisticsServiceA());

                case "externalb":
                    return new LogisticsAdapterB(new ExternalLogisticsServiceB());

                case "externalc":
                    return new LogisticsAdapterC(new ExternalLogisticsServiceC());

                default:
                    throw new ArgumentException("Неизвестный тип службы доставки");
            }
        }
    }
}