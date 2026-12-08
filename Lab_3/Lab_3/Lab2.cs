using System.Collections.Concurrent;
using System.Diagnostics;

namespace Lab_3;

class Lab2
{
    private static readonly object OutputLock = new();

    public static void Run()
    {
        RunSimulationAsync().GetAwaiter().GetResult();
    }

    private static async Task RunSimulationAsync()
    {
        Console.WriteLine("Модель работы пиццерии");
        Console.WriteLine();

        int bakerCount = Program.ReadInt("Количество пекарей: ", 1, 20);
        var experience = new int[bakerCount];

        for (int i = 0; i < bakerCount; i++)
        {
            experience[i] = Program.ReadInt($"Опыт пекаря {i + 1} (лет): ", 0, 40);
        }

        int courierCount = Program.ReadInt("Количество курьеров: ", 1, 20);
        int trunkCapacity = Program.ReadInt("Вместимость багажника одного курьера: ", 1, 20);
        int warehouseCapacity = Program.ReadInt("Вместимость склада готовой продукции: ", 1, 100);
        int orderCount = Program.ReadInt("Количество заказов на смену: ", 1, 200);
        int basePreparationMilliseconds = Program.ReadInt("Базовое время приготовления одной пиццы, мс (50–10000): ", 50, 10000);
        int deliveryMilliseconds = Program.ReadInt("Время доставки одного заказа, мс (50–10000): ", 50, 10000);
        int freeDeliveryLimitSeconds = Program.ReadInt("Лимит выполнения заказа для бесплатной пиццы, сек.: ", 1, 3600);
        Console.WriteLine();

        var pendingOrders = new ConcurrentQueue<PizzaOrder>();
        var warehouse = new BlockingCollection<PizzaOrder>(warehouseCapacity);
        var bakerWorkloads = new int[bakerCount];
        var courierWorkloads = new int[courierCount];
        int warehouseWaits = 0;
        int courierWaits = 0;

        for (int i = 1; i <= orderCount; i++)
        {
            pendingOrders.Enqueue(new PizzaOrder(i));
            Log(i, "заказ принят, ожидает пекаря");
        }

        Task[] bakers = new Task[bakerCount];

        for (int i = 0; i < bakerCount; i++)
        {
            int bakerId = i;
            bakers[i] = Task.Run(async () =>
            {
                while (pendingOrders.TryDequeue(out PizzaOrder order))
                {
                    Interlocked.Increment(ref bakerWorkloads[bakerId]);
                    Log(order.Id, $"пекарь {bakerId + 1} (опыт {experience[bakerId]} лет) начал приготовление");

                    int preparationTime = Math.Max(50, basePreparationMilliseconds * (41 - experience[bakerId]) / 40);
                    await Task.Delay(preparationTime);
                    order.ReadyAt = Stopwatch.GetTimestamp();
                    Log(order.Id, $"пицца готова, пекарь {bakerId + 1} резервирует место на складе");

                    bool waitReported = false;

                    while (!warehouse.TryAdd(order, 250))
                    {
                        if (!waitReported)
                        {
                            Interlocked.Increment(ref warehouseWaits);
                            Log(order.Id, "пекарь ожидает свободное место на складе");
                            waitReported = true;
                        }
                    }

                    Log(order.Id, "пицца помещена на склад");
                }
            });
        }

        Task[] couriers = new Task[courierCount];

        for (int i = 0; i < courierCount; i++)
        {
            int courierId = i;
            couriers[i] = Task.Run(async () =>
            {
                while (true)
                {
                    if (!warehouse.TryTake(out PizzaOrder firstOrder, 250))
                    {
                        if (warehouse.IsCompleted)
                        {
                            break;
                        }

                        Interlocked.Increment(ref courierWaits);
                        continue;
                    }

                    var batch = new List<PizzaOrder> { firstOrder };

                    while (batch.Count < trunkCapacity && warehouse.TryTake(out PizzaOrder nextOrder))
                    {
                        batch.Add(nextOrder);
                    }

                    foreach (PizzaOrder order in batch)
                    {
                        Log(order.Id, $"курьер {courierId + 1} забрал заказ со склада");
                    }

                    for (int j = 0; j < batch.Count; j++)
                    {
                        PizzaOrder order = batch[j];
                        Interlocked.Increment(ref courierWorkloads[courierId]);
                        Log(order.Id, $"курьер {courierId + 1} доставляет пиццу");
                        await Task.Delay(deliveryMilliseconds);

                        double elapsedSeconds = (Stopwatch.GetTimestamp() - order.CreatedAt) / (double)Stopwatch.Frequency;
                        string paymentStatus = elapsedSeconds > freeDeliveryLimitSeconds
                            ? "заказ доставлен бесплатно: превышен лимит времени"
                            : "заказ доставлен, оплата обычная";
                        Log(order.Id, $"{paymentStatus} ({elapsedSeconds:F1} сек.)");
                    }
                }
            });
        }

        await Task.WhenAll(bakers);
        warehouse.CompleteAdding();
        await Task.WhenAll(couriers);

        Console.WriteLine();
        Console.WriteLine("Смена завершена.");
    }

    private static void Log(int orderId, string state)
    {
        lock (OutputLock)
        {
            Console.WriteLine($"[Заказ {orderId}] {state}");
        }
    }
}

class PizzaOrder
{
    public PizzaOrder(int id)
    {
        Id = id;
        CreatedAt = Stopwatch.GetTimestamp();
    }

    public int Id { get; }
    public long CreatedAt { get; }
    public long ReadyAt { get; set; }
}
