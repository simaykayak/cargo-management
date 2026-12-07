using System;

struct PackageDimensions
{
    public double Width;
    public double Length;
    public double Height;

    public PackageDimensions(double width, double length, double height)
    {
        Width = width;
        Length = length;
        Height = height;
    }
}

class Shipment : IComparable<Shipment>
{
    public int Number { get; }

    public Shipment(int number)
    {
        Number = number;
    }
    public string Sender { get; set; } = "";
    public string Recipient { get; set; } = "";
    public string City { get; set; } = "";
    public double Weight { get; set; }
    public int Distance { get; set; }
    public PackageDimensions Dimensions { get; set; }
    public string Status { get; set; } = "Preparing";
    public double Fee
    {
        get { return CalculateFee(Weight, Distance); }
    }

    public static double CalculateFee(double weight, int distance)
    {
        double fee = 50 + 12 * weight + 0.75 * distance;
        if (weight > 20)
        {
            fee *= 1.15;
        }
        return fee;
    }

    public int CompareTo(Shipment other)
    {
        if (other == null)
        {
            return 1;
        }
        return Number.CompareTo(other.Number);
    }

    public override string ToString()
    {
        return $"#{Number} | {Sender} -> {Recipient}, {City} | {Weight:F2} kg, {Distance} km | " +
            $"{Dimensions.Width} x {Dimensions.Length} x {Dimensions.Height} cm | {Fee:F2} TRY | {Status}";
    }
}