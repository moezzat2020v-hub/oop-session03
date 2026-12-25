using Ass_Opp_02;

public class DeliveryCenter
{
    private readonly Shipment[] _shipments = new Shipment[20];

    public string CenterName { get; set; } = "Default Center";

    // Aggregation: Driver exists independently
    public Driver? Driver { get; set; }

    public Shipment? this[int i]
    {
        get => (i >= 0 && i < _shipments.Length) ? _shipments[i] : null;
        set { if (i >= 0 && i < _shipments.Length) _shipments[i] = value!; }
    }

    public Shipment? this[string code]
    {
        get
        {
            foreach (var s in _shipments)
                if (s != null && s.TrackingCode.Equals(code, StringComparison.OrdinalIgnoreCase)) return s;
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < _shipments.Length; i++)
            if (_shipments[i] == null) { _shipments[i] = shipment; return true; }
        return false;
    }

    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < _shipments.Length; i++)
            if (_shipments[i] != null && _shipments[i].TrackingCode.Equals(code, StringComparison.OrdinalIgnoreCase))
            { _shipments[i] = null!; return true; }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"Delivery Center\nDriver: {Driver?.FullName ?? "None"}");
        foreach (var s in _shipments)
            if (s != null) { s.PrintShipment(); Console.WriteLine(); }
    }
}