using System;
using System.Collections.Generic;

namespace GarmentsOrderAndShipmentTrackingManagementSystem.Models;

public partial class Shipment
{
    public int ShipmentId { get; set; }

    public int OrderId { get; set; }

    public string TrackingNumber { get; set; } = null!;

    public DateOnly ShipmentDate { get; set; }

    public DateOnly ExpectedDeliveryDate { get; set; }

    public string ShippingMethod { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? Remarks { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<ShipmentStatusHistory> ShipmentStatusHistories { get; set; } = new List<ShipmentStatusHistory>();
}
