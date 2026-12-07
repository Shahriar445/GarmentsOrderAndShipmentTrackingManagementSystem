using System;
using System.Collections.Generic;

namespace GarmentsOrderAndShipmentTrackingManagementSystem.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int BuyerId { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly ExpectedDeliveryDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public virtual Buyer Buyer { get; set; } = null!;

    public virtual ApplicationUser CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
