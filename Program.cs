using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

struct StatusChange
{
    public int Number;
    public string PreviousStatus;
    public int[] PreviousQueue;

    public StatusChange(int number, string previousStatus, int[] previousQueue)
    {
        Number = number;
        PreviousStatus = previousStatus;
        PreviousQueue = previousQueue;
    }
}

static class Program
{
    static readonly List<Shipment> shipments = new List<Shipment>();
    static readonly Dictionary<int, Shipment> index = new Dictionary<int, Shipment>();
    static readonly Queue<int> queue = new Queue<int>();
    static readonly Stack<StatusChange> history = new Stack<StatusChange>();
    static readonly LinkedList<string> route = new LinkedList<string>(new[] { "Depot", "Cankaya", "Kizilay", "Etimesgut" });
    static readonly int[,] branchCounts =
    {
        { 12, 18, 15, 22, 19, 10, 5 },
        { 25, 21, 30, 28, 32, 20, 12 },
        { 9, 14, 11, 16, 13, 8, 4 }
    };

    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (Array.IndexOf(args, "--demo") >= 0)
            AddDemoShipments();

        try
        {
            while (true)
            {
                ShowMenu();
                switch (Read("Select an option: "))
                {
                    case "1": AddShipment(); break;
                    case "2": PrintShipments(shipments); break;
                    case "3": SearchShipments(); break;
                    case "4": UpdateShipment(); break;
                    case "5": EnqueueShipment(); break;
                    case "6": ProcessNextShipment(); break;
                    case "7": Undo(); break;
                    case "8": SortShipments(); break;
                    case "9": ShowStatistics(); break;
                    case "10": EditRoute(); break;
                    case "11": MarkDelivered(); break;
                    case "12": ShowRegions(); break;
                    case "13": ShowCollectionExamples(); break;
                    case "14": DeleteShipment(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid option. Please try again."); break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Input ended.");
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("");
        Console.WriteLine("CARGO MANAGEMENT SYSTEM");
        Console.WriteLine("1 - Add Shipment              8 - Sort Shipments");
        Console.WriteLine("2 - List Shipments             9 - Branch Statistics");
        Console.WriteLine("3 - Search Shipments          10 - Delivery Route");
        Console.WriteLine("4 - Update Shipment           11 - Mark Shipment Delivered");
        Console.WriteLine("5 - Add to Delivery Queue     12 - Regions and Ready Shipments");
        Console.WriteLine("6 - Process Next Shipment     13 - Collection Examples");
        Console.WriteLine("7 - Undo Last Status Change   14 - Delete Shipment");
        Console.WriteLine("0 - Exit");
    }

    static string Read(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        if (input == null)
        {
            throw new EndOfStreamException();
        }
        return input.Trim();
    }

    static string ReadName(string prompt)
    {
        while (true)
        {
            string value = Read(prompt);
            if (value.Length > 0) return value;
            Console.WriteLine("Enter a non-empty value.");
        }
    }

    static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            if (int.TryParse(Read(prompt), out int value) && value > 0) return value;
            Console.WriteLine("Enter a positive whole number.");
        }
    }

    static double ReadPositiveNumber(string prompt)
    {
        while (true)
        {
            if (double.TryParse(Read(prompt), NumberStyles.Float, CultureInfo.InvariantCulture,
                out double value) && double.IsFinite(value) && value > 0) return value;
            Console.WriteLine("Enter a positive number. Use a decimal point.");
        }
    }

    static void AddShipment()
    {
        int number = ReadPositiveInt("Unique shipment number: ");
        if (index.ContainsKey(number))
        {
            Console.WriteLine("That shipment number already exists.");
            return;
        }

        Shipment shipment = new Shipment(number);
        ReadDetails(shipment);
        Register(shipment);
        Console.WriteLine($"Shipment added. Fee: {shipment.Fee:F2} TRY.");
    }

    static void ReadDetails(Shipment shipment)
    {
        string sender = ReadName("Sender: ");
        string recipient = ReadName("Recipient: ");
        string city = ReadName("Destination city: ");
        double weight = ReadPositiveNumber("Weight (kg): ");
        int distance = ReadPositiveInt("Distance (km): ");
        var dimensions = new PackageDimensions(ReadPositiveNumber("Width (cm): "),
            ReadPositiveNumber("Length (cm): "), ReadPositiveNumber("Height (cm): "));

        shipment.Sender = sender;
        shipment.Recipient = recipient;
        shipment.City = city;
        shipment.Weight = weight;
        shipment.Distance = distance;
        shipment.Dimensions = dimensions;
    }

    static void Register(Shipment shipment)
    {
        index.Add(shipment.Number, shipment);
        shipments.Add(shipment);
    }

    static void PrintShipments(List<Shipment> items)
    {
        if (items.Count == 0) Console.WriteLine("No shipments found.");
        foreach (Shipment item in items) Console.WriteLine(item);
    }

    static Shipment FindLinear(int number)
    {
        for (int i = 0; i < shipments.Count; i++)
            if (shipments[i].Number == number) return shipments[i];
        return null;
    }

    static Shipment FindByInput()
    {
        int number = ReadPositiveInt("Shipment number: ");
        if (index.TryGetValue(number, out Shipment shipment)) return shipment;
        Console.WriteLine("Shipment not found.");
        return null;
    }

    static void SearchShipments()
    {
        string option = Read("1 - Number (linear), 2 - Recipient, 3 - Status, 4 - Number (dictionary): ");
        switch (option)
        {
            case "1":
                Shipment match = FindLinear(ReadPositiveInt("Shipment number: "));
                Console.WriteLine(match?.ToString() ?? "Shipment not found.");
                break;
            case "2":
            case "3":
                string query = ReadName(option == "2" ? "Recipient: " :
                    "Status (Preparing, Queued, Out for delivery, Delivered): ");
                int count = 0;
                foreach (Shipment item in shipments)
                {
                    string field = option == "2" ? item.Recipient : item.Status;
                    if (field.Equals(query, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(item);
                        count++;
                    }
                }
                Console.WriteLine($"Matches: {count}");
                break;
            case "4":
                Shipment shipment = FindByInput();
                if (shipment != null) Console.WriteLine(shipment);
                break;
            default: Console.WriteLine("Invalid search option."); break;
        }
    }

    static void UpdateShipment()
    {
        Shipment shipment = FindByInput();
        if (shipment == null) return;
        ReadDetails(shipment);
        Console.WriteLine($"Shipment updated. Fee: {shipment.Fee:F2} TRY.");
    }

    static void SortShipments()
    {
        string option = Read("1 - Weight, 2 - Fee (descending), 3 - Distance, 4 - Shipment number: ");
        if (option != "1" && option != "2" && option != "3" && option != "4")
        {
            Console.WriteLine("Invalid sort option.");
            return;
        }

        var sorted = new List<Shipment>(shipments);
        for (int end = sorted.Count - 1; end > 0; end--)
        {
            for (int i = 0; i < end; i++)
            {
                Shipment left = sorted[i];
                Shipment right = sorted[i + 1];
                int comparison;
                switch (option)
                {
                    case "1":
                        comparison = left.Weight.CompareTo(right.Weight);
                        break;
                    case "2":
                        comparison = right.Fee.CompareTo(left.Fee);
                        break;
                    case "3":
                        comparison = left.Distance.CompareTo(right.Distance);
                        break;
                    default:
                        comparison = left.CompareTo(right);
                        break;
                }
                if (comparison > 0)
                {
                    sorted[i] = right;
                    sorted[i + 1] = left;
                }
            }
        }
        PrintShipments(sorted);
    }

    static void Remember(Shipment shipment)
    {
        history.Push(new StatusChange(shipment.Number, shipment.Status, queue.ToArray()));
    }

    static void EnqueueShipment()
    {
        Shipment shipment = FindByInput();
        if (shipment == null) return;
        if (shipment.Status != "Preparing" || queue.Contains(shipment.Number))
        {
            Console.WriteLine("Only preparing shipments can be queued once.");
            return;
        }
        Remember(shipment);
        queue.Enqueue(shipment.Number);
        shipment.Status = "Queued";
        ShowQueue();
    }

    static void ShowQueue()
    {
        Console.WriteLine(queue.Count == 0 ? "Queue is empty." :
            $"Queue count: {queue.Count}. Next shipment: #{queue.Peek()}.");
    }

    static void ProcessNextShipment()
    {
        if (queue.Count == 0)
        {
            ShowQueue();
            return;
        }
        Shipment shipment = index[queue.Peek()];
        Remember(shipment);
        queue.Dequeue();
        shipment.Status = "Out for delivery";
        Console.WriteLine($"Shipment #{shipment.Number} is out for delivery.");
        ShowQueue();
    }

    static void MarkDelivered()
    {
        Shipment shipment = FindByInput();
        if (shipment == null) return;
        if (shipment.Status != "Out for delivery")
        {
            Console.WriteLine("Only shipments out for delivery can be marked delivered.");
            return;
        }
        Remember(shipment);
        shipment.Status = "Delivered";
        Console.WriteLine($"Shipment #{shipment.Number} delivered.");
    }

    static void Undo()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("No status change to undo.");
            return;
        }
        StatusChange action = history.Pop();
        index[action.Number].Status = action.PreviousStatus;
        queue.Clear();
        foreach (int number in action.PreviousQueue) queue.Enqueue(number);
        Console.WriteLine($"Shipment #{action.Number} restored to {action.PreviousStatus}.");
        ShowQueue();
    }

    static void DeleteShipment()
    {
        Shipment shipment = FindByInput();
        if (shipment == null) return;
        if (shipment.Status != "Preparing")
        {
            Console.WriteLine("Only preparing shipments can be deleted.");
            return;
        }
        shipments.Remove(shipment);
        index.Remove(shipment.Number);
        Console.WriteLine($"Shipment #{shipment.Number} deleted.");
    }

    static int TotalCount()
    {
        return shipments.Count;
    }

    static double TotalWeight()
    {
        double total = 0;
        foreach (Shipment item in shipments) total += item.Weight;
        return total;
    }

    static double AverageWeight()
    {
        if (shipments.Count == 0)
        {
            return 0;
        }
        return TotalWeight() / shipments.Count;
    }

    static Shipment Heaviest()
    {
        Shipment result = null;
        foreach (Shipment item in shipments)
            if (result == null || item.Weight > result.Weight) result = item;
        return result;
    }

    static Shipment Lightest()
    {
        Shipment result = null;
        foreach (Shipment item in shipments)
            if (result == null || item.Weight < result.Weight) result = item;
        return result;
    }

    static Shipment HighestFee()
    {
        Shipment result = null;
        foreach (Shipment item in shipments)
            if (result == null || item.Fee > result.Fee) result = item;
        return result;
    }

    static double TotalFees()
    {
        double total = 0;
        foreach (Shipment item in shipments) total += item.Fee;
        return total;
    }

    static double DeliveredPercentage()
    {
        int count = 0;
        foreach (Shipment item in shipments)
            if (item.Status == "Delivered") count++;
        return shipments.Count == 0 ? 0 : 100.0 * count / shipments.Count;
    }

    static int CountOverTenKg()
    {
        int count = 0;
        foreach (Shipment item in shipments)
            if (item.Weight > 10) count++;
        return count;
    }

    static double AverageDistance()
    {
        double total = 0;
        foreach (Shipment item in shipments) total += item.Distance;
        return shipments.Count == 0 ? 0 : total / shipments.Count;
    }

    static void ShowStatistics()
    {
        Console.WriteLine($"Shipments: {TotalCount()}");
        Console.WriteLine($"Total weight: {TotalWeight():F2} kg");
        Console.WriteLine($"Average weight: {AverageWeight():F2} kg");
        Console.WriteLine($"Heaviest: {Heaviest()?.ToString() ?? "None"}");
        Console.WriteLine($"Lightest: {Lightest()?.ToString() ?? "None"}");
        Console.WriteLine($"Highest fee: {HighestFee()?.ToString() ?? "None"}");
        Console.WriteLine($"Expected revenue: {TotalFees():F2} TRY");
        Console.WriteLine($"Delivered: {DeliveredPercentage():F2}%");
        Console.WriteLine($"Shipments over 10 kg: {CountOverTenKg()}");
        Console.WriteLine($"Average distance: {AverageDistance():F2} km");

        string[] branches = { "Ankara", "Istanbul", "Izmir" };
        string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        int[] branchTotals = new int[branches.Length];
        int[] dayTotals = new int[days.Length];
        int companyTotal = 0;
        int busiestBranch = 0;
        int busiestDay = 0;
        Console.WriteLine("Weekly branch report (sample data)");
        for (int branch = 0; branch < branches.Length; branch++)
        {
            for (int day = 0; day < days.Length; day++)
            {
                int count = branchCounts[branch, day];
                branchTotals[branch] += count;
                dayTotals[day] += count;
                companyTotal += count;
            }
            if (branchTotals[branch] > branchTotals[busiestBranch]) busiestBranch = branch;
            Console.WriteLine($"{branches[branch]}: {branchTotals[branch]}, daily average " +
                $"{(double)branchTotals[branch] / days.Length:F2}");
        }
        for (int day = 0; day < days.Length; day++)
        {
            if (dayTotals[day] > dayTotals[busiestDay]) busiestDay = day;
            Console.WriteLine($"{days[day]}: {dayTotals[day]}");
        }
        Console.WriteLine($"Company total: {companyTotal}. Busiest branch: {branches[busiestBranch]}. " +
            $"Busiest day: {days[busiestDay]}.");
    }

    static void EditRoute()
    {
        Console.WriteLine($"Route: {string.Join(" -> ", route)}");
        Console.WriteLine($"First: {route.First?.Value ?? "None"}. Last: {route.Last?.Value ?? "None"}.");
        string option = Read("1 - Add first, 2 - Add last, 3 - Insert before, 4 - Insert after, 5 - Remove, 0 - Back: ");
        switch (option)
        {
            case "0": return;
            case "1": route.AddFirst(ReadName("New stop: ")); break;
            case "2": route.AddLast(ReadName("New stop: ")); break;
            case "3":
            case "4":
            case "5":
                var stop = route.Find(ReadName("Existing stop (exact name): "));
                if (stop == null)
                {
                    Console.WriteLine("Stop not found.");
                    return;
                }
                if (option == "3") route.AddBefore(stop, ReadName("New stop: "));
                else if (option == "4") route.AddAfter(stop, ReadName("New stop: "));
                else route.Remove(stop);
                break;
            default: Console.WriteLine("Invalid route option."); return;
        }
        Console.WriteLine($"Route: {string.Join(" -> ", route)}");
    }

    static void ShowRegions()
    {
        var cities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var ready = new SortedSet<int>();
        foreach (Shipment item in shipments)
        {
            if (item.Status == "Delivered") cities.Add(item.City);
            if (item.Status == "Queued") ready.Add(item.Number);
        }
        Console.WriteLine($"Delivered cities ({cities.Count}): {string.Join(", ", cities)}");
        Console.WriteLine($"Ready shipments: {string.Join(", ", ready)}");

        var first = new HashSet<string> { "Ankara", "Eskisehir", "Konya" };
        var second = new HashSet<string> { "Istanbul", "Eskisehir", "Bursa" };
        var shared = new HashSet<string>(first);
        var exclusive = new HashSet<string>(first);
        var all = new HashSet<string>(first);
        shared.IntersectWith(second);
        exclusive.SymmetricExceptWith(second);
        all.UnionWith(second);
        Console.WriteLine($"Shared cities (sample): {string.Join(", ", shared)}");
        Console.WriteLine($"Cities served by exactly one branch (sample): {string.Join(", ", exclusive)}");
        Console.WriteLine($"All cities (sample): {string.Join(", ", all)}");
    }

    static void ShowCollectionExamples()
    {
        var mixed = new ArrayList { 1001, "Sample shipment", 5.5 };
        foreach (object value in mixed)
        {
            if (value is int) Console.WriteLine($"Integer: {value}");
            else if (value is string) Console.WriteLine($"Text: {value}");
            else if (value is double) Console.WriteLine($"Decimal: {value}");
        }

        ShowHashtableExample();

        var recipients = new SortedList<int, string>();
        var statuses = new SortedDictionary<int, string>();
        foreach (Shipment item in shipments)
        {
            recipients.Add(item.Number, item.Recipient);
            statuses.Add(item.Number, item.Status);
        }
        if (shipments.Count > 0)
        {
            Shipment found = shipments[0];
            Shipment alias = found;
            PackageDimensions original = found.Dimensions;
            PackageDimensions copy = original;
            copy.Width = 99;
            Console.WriteLine($"Class variables share the same object: {ReferenceEquals(alias, found)}");
            Console.WriteLine($"Struct width before and after copying: {original.Width}, {copy.Width}");
        }
        foreach (var item in recipients) Console.WriteLine($"#{item.Key}: {item.Value} | {statuses[item.Key]}");

        int[] counts = { 12, 18, 15, 22, 19, 10, 5 };
        Array.Sort(counts);
        Console.WriteLine($"Sorted sample daily counts: {string.Join(", ", counts)}");
    }

    static void ShowHashtableExample()
    {
        Hashtable table = new Hashtable();
        Shipment example = new Shipment(9001);
        table.Add(example.Number, example);

        if (table[9001] is Shipment found)
        {
            Console.WriteLine($"Hashtable lookup: #{found.Number}, status: {found.Status}");
            found.Status = "Out for delivery";
            Console.WriteLine($"Hashtable updated status: {found.Status}");
        }
    }

    static void AddDemoShipments()
    {
        for (int i = 1; i <= 20; i++)
        {
            Register(new Shipment(1000 + i)
            {
                Sender = $"Sender {i}",
                Recipient = i <= 2 ? "Alex Morgan" : $"Recipient {i}",
                City = i % 2 == 0 ? "Izmir" : "Ankara",
                Weight = i + 1,
                Distance = i * 10,
                Dimensions = new PackageDimensions(20, 30, 10)
            });
        }
    }
}