#region Theoretical Questions
#region Q1
//a) Abstraction is hiding the implementation details and show the only features of  the object
//b) to make the code more flexible and reusable - reduces complexity - make the code more secure - improves maintainability
#endregion

#region Q2
//a) Abstract class : achieves IS A relationship - can have fields - can have abstract and concrete methods - uses access modifiers - have constructors - can inherit only one abstract class
//   Interface : achieves Can Do relationship - can't have fields -  after c# 8 it can have default methods - mathods are public by default - doesn't have constructors - can implement more than one interface

//b) Using interface instead of abstract class when there are more than one class can do the same behaviors

//c) Abstract classes can't do multiple inheritance - Intefaces can do multiple implementation

#endregion
#endregion

#region Practical
using OOP_03;
using OOP_02;
using OOP_01;
using OOP_04;

#region Instances Creation
int size = 3;
StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress(15, "Tahrir Street", "Cairo"));
ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 4, 50, new DeliveryAddress(20, "Nasr City", "Cairo"), 30);
InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8, 100, new DeliveryAddress(25, "Bitash", "Alex"), "Germany", 120);

DeliveryCenter deliveryCenter = new DeliveryCenter(size);
deliveryCenter.Shipment = [standardShipment, expressShipment, internationalShipment];
#endregion
Console.WriteLine("-----------------------------------------");
#region Print Shipment Details
deliveryCenter.PrintAllShipments();
#endregion

#region Print Tracking Status
ITrackable[] t = [standardShipment, expressShipment, internationalShipment];
deliveryCenter.PrintTrackingStatus(t);
Console.WriteLine("-----------------------------------------");
#endregion

#region Print Insurance
IInsurable[] i = [standardShipment, expressShipment, internationalShipment];
deliveryCenter.PrintInsurance(i);
#endregion
#endregion