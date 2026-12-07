# Cargo Management System

A C# console application for registering, searching, sorting, dispatching, and tracking shipments. It includes a weekly branch report and an editable delivery route. Shipments are stored in memory for the current session.

## Project files

| File | Purpose |
| --- | --- |
| `CargoManagement.csproj` | Console project targeting .NET 10 |
| `Program.cs` | Menu, shipment operations, collection examples, and reports |
| `Shipment.cs` | Shipment class, package dimensions struct, pricing, and number comparison |

Put all three files and this README in the same folder. Open the folder in VS Code or open the project file in Visual Studio. With the .NET 10 SDK installed, run the following command from the project folder.

```sh
dotnet run
```

To start with 20 sample shipments numbered 1001 through 1020, run:

```sh
dotnet run -- --demo
```

Use a decimal point for weight and package dimensions. A shipment progresses from **Preparing → Queued → Out for delivery → Delivered**. Option 7 undoes the last status change and restores the previous queue order. Option 14 deletes a shipment in the Preparing state. Weekly branch totals and branch service areas use sample data.

## Algorithms

### Register a shipment

```mermaid
flowchart TD
    A([Start]) --> B[Read a positive shipment number]
    B --> C{Number already registered?}
    C -- Yes --> D[Show duplicate message]
    C -- No --> E[Read shipment details and retry invalid fields]
    E --> F[Set Preparing status and calculate the fee]
    F --> G[Add to the list and dictionary]
    G --> H[Show confirmation]
    H --> I([End])
    D --> I
```

```text
READ a positive shipment number
IF the number exists in the dictionary, report the duplicate and RETURN
READ sender, recipient, city, positive weight, distance, and dimensions
CREATE the shipment with status Preparing
ADD it to the list and dictionary
DISPLAY the fee
```

The fee is 50 TRY plus 12 TRY per kilogram and 0.75 TRY per kilometer. Shipments above 20 kg receive a 15% surcharge on that amount.

### Search by number

```mermaid
flowchart TD
    A([Start]) --> B[Read the shipment number]
    B --> C[Start at index 0]
    C --> D{More shipments?}
    D -- No --> E[Show not found]
    D -- Yes --> F{Number matches?}
    F -- No --> G[Advance the index]
    G --> D
    F -- Yes --> H[Display the shipment]
    H --> I([End])
    E --> I
```

```text
READ the shipment number
FOR each index in the shipment list
    IF the number matches, DISPLAY the shipment and RETURN
DISPLAY Shipment not found
```

### Process the next shipment

```mermaid
flowchart TD
    A([Start]) --> B{Queue empty?}
    B -- Yes --> C[Show queue is empty]
    B -- No --> D[Look up the first shipment]
    D --> E[Save the old status and queue order]
    E --> F[Dequeue and set status to Out for delivery]
    F --> G[Display the result and queue status]
    G --> H([End])
    C --> H
```

```text
IF the queue is empty, DISPLAY a message and RETURN
LOOK UP the shipment at the front of the queue
PUSH its old status and the current queue order onto the undo stack
REMOVE the first number from the queue
SET the shipment status to Out for delivery
DISPLAY the updated queue status
```

### Comparison counts

A successful linear search uses one comparison when the match is first and up to n comparisons when it is last. A missing number requires n comparisons. This version of Bubble Sort always compares adjacent shipments n(n−1)/2 times because it runs every pass.

| Shipments | Linear search, missing number | Bubble Sort |
| ---: | ---: | ---: |
| 5 | 5 | 10 |
| 10 | 10 | 45 |
| 20 | 20 | 190 |

## Test checklist

Start with `dotnet run -- --demo`. Use a fresh demo session if earlier tests have changed the state.

1. Choose **2** and confirm that all 20 shipments appear, from 1001 to 1020.
2. Choose **1** and enter **1001**. The program should reject the duplicate.
3. Choose **1** with a new number and enter **-2** for the weight. The program should ask for the weight again.
4. Choose **3 → 1**. Search for **1001** and **9999** in separate searches. The first should appear and the second should report that it was not found. Repeat with **3 → 4** for dictionary lookup.
5. Search for **1001**. Its 2 kg weight and 10 km distance give **81.50 TRY**. Shipment **1020** should cost **519.80 TRY**, including the surcharge.
6. Choose **8** and try all four options. In demo data, weight, distance, and number sorts start at **1001**. The descending fee sort starts at **1020**.
7. Choose **5** twice and enqueue **1002**, then **1001**. Choose **6** twice. Shipment **1002** should be dispatched first.
8. Choose **7** after dispatching **1001**. It should return to **Queued** and be next in line.
9. Choose **9** in a fresh demo session. Check **20** shipments, **230.00 kg** total weight, **11.50 kg** average weight, and **105.00 km** average distance.
10. In the same report, check **101** for Ankara, **168** for Istanbul, **75** for Izmir, and **344** for the company. Istanbul is the busiest branch and Thursday is the busiest day with **66**.
11. Queue and dispatch **1001** and **1003**, then mark both delivered using **11**. Choose **12**. Ankara should appear once in the delivered cities.
12. Choose **10 → 3**, target **Kizilay**, and enter **Hospital**. Confirm that Hospital appears immediately before Kizilay.
13. Enter **99** at the main menu. An error message should appear and the menu should open again.