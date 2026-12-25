using Ass_Opp_02;

var driver = new Driver { DriverId = 1, FullName = "Ahmed Mohamed", PhoneNumber = "01000000000" };
var center = new DeliveryCenter { CenterName = "Cairo Center", Driver = driver };

var s1 = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir", 15));
var s2 = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 10), 30m);
var s3 = new InternationalShipment("SH003", "Television", 8m, 120m, new DeliveryAddress("Berlin", "Main", 5), "Germany", 100m);

center.AddShipment(s1);
center.AddShipment(s2);
center.AddShipment(s3);
center.PrintAllShipments();

Console.WriteLine("Printing Using DeliveryHelper...");
DeliveryHelper.PrintShipmentDetails(s1);
DeliveryHelper.PrintShipmentDetails(s2);
DeliveryHelper.PrintShipmentDetails(s3);

Console.WriteLine($"\nUpdating Weight.\nOriginal Weight: {s1.Weight} KG");
s1.UpdateWeight(5m);
Console.WriteLine($"Updated Weight: {s1.Weight} KG");
s1.UpdateWeight(5m, 0.5m);
Console.WriteLine($"Updated Weight After Packing: {s1.Weight} KG");

Shipment[] mixed = [s1, s2, s3];
Console.WriteLine("\nPrinting Using Shipment[]");
foreach (var s in mixed) s.PrintShipment();

var priority = new PriorityInternationalShipment("SH004", "Server", 5m, 200m, new DeliveryAddress("Berlin", "Port", 2), "Germany", 150m);
priority.GenerateCustomsReport();

var completed = new CompletedShipment("SH000");
Console.WriteLine($"Completed Shipment: {completed.TrackingCode}");