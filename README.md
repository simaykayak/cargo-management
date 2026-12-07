# Cargo Management System

A simple C# console app for adding, searching, sorting, and delivering shipments. Data is kept in memory during the session.

## How to Run

Open the project folder in a terminal. With the .NET 10 SDK installed, run:

```sh
dotnet run
```

To start with 20 sample shipments, run `dotnet run -- --demo`. Choose **2** to list shipments or **0** to exit.

## How It Works

### Add a Shipment

Flow: Start → Enter the shipment number → Check for duplicates → Enter details → Save → End.

```text
Read the shipment number.
If the number already exists, show an error and finish.
Read the details. Ask again for any invalid value.
Add the shipment to the list and dictionary.
Show the fee and finish.
```

### Search by Shipment Number

Flow: Start → Enter a number → Check each shipment → Show the match or a message → End.

```text
Read the shipment number.
For each shipment, compare its number with the input.
If the numbers match, show the shipment and finish.
If the list ends, show "Shipment not found."
```

### Process the Next Shipment

Flow: Start → Check the queue → Save the previous state → Process the first shipment → End. If the queue is empty, show a message and end.

```text
If the queue is empty, show a message and finish.
Get the shipment at the front of the queue.
Save its old status and queue order for undo.
Remove it from the queue and set it to "Out for delivery."
```

For 5, 10, and 20 shipments, a missing number takes 5, 10, and 20 comparisons with linear search. Bubble Sort takes 10, 45, and 190 comparisons for those same list sizes.

## Test Checklist

Start with `dotnet run -- --demo`. Restart the demo when you need the original data.

- [ ] List shipments and check that all 20 appear.
- [ ] Try to add shipment 1001 again. The program should reject it.
- [ ] Enter a negative weight. The program should ask for the weight again.
- [ ] Search for 1001 and 9999. Only 1001 should be found.
- [ ] Check the fees for 1001 and 1020. They should be 81.50 TRY and 519.80 TRY.
- [ ] Try all four sort options. The descending fee sort starts with 1020. The other sorts start with 1001.
- [ ] Queue 1002, then 1001. Process both and check that 1002 goes first.
- [ ] Undo the last dispatch. Shipment 1001 should return to the front of the queue.
- [ ] Check the demo statistics. Total weight is 230.00 kg and average weight is 11.50 kg.
- [ ] Check the weekly branch report. The company total is 344.
- [ ] Mark 1001 and 1003 as delivered after dispatching both. Ankara should appear once in the delivered cities.
- [ ] Insert Hospital before Kizilay in the route and check the new order.
- [ ] Enter 99. The menu should show an error and stay open.