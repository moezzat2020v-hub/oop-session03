using Ass_Opp_02;


public class Shipment
{
    private string _trackingCode = "SH-DEFAULT";
    private string _description = "Unknown";
    private decimal _weight = 1m;
    private decimal _deliveryFee = 50m;

    public string TrackingCode
    {
        get => _trackingCode;
        private set { if (!string.IsNullOrWhiteSpace(value)) _trackingCode = value.Trim(); }
    }

    public string Description
    {
        get => _description;
        set { if (!string.IsNullOrWhiteSpace(value)) _description = value.Trim(); }
    }

    public decimal Weight
    {
        get => _weight;
        private set { if (value > 0) _weight = value; }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        private set { if (value > 0) _deliveryFee = value; }
    }

    // Composition: Shipment owns its DeliveryAddress
    public DeliveryAddress Address { get; set; }
    public DeliveryAddress Destination { get => Address; set => Address = value; }

    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Cairo", "Unknown", 1)) { }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Address = address;
    }

    public void UpdateDeliveryFee(decimal newFee) { if (newFee > 0) DeliveryFee = newFee; }

    public void UpdateWeight(decimal newWeight) { if (newWeight > 0) Weight = newWeight; }

    public void UpdateWeight(decimal newWeight, decimal packingWeight)
    {
        if (newWeight > 0 && packingWeight >= 0) Weight = newWeight + packingWeight;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}