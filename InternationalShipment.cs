using Ass_Opp_02;

public class InternationalShipment : Shipment
{
    private string _country = "Unknown";
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _country;
        set { if (!string.IsNullOrWhiteSpace(value)) _country = value.Trim(); }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set { if (value >= 0) _customsFee = value; }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

    public InternationalShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress addr, string country, decimal customsFee)
        : base(code, desc, weight, fee, addr)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public virtual void GenerateCustomsReport() =>
        Console.WriteLine($"Customs report for {TrackingCode} -> {DestinationCountry}");

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        base.PrintShipment();
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}