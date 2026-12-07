using System;
using System.Collections.Generic;

namespace GarmentsOrderAndShipmentTrackingManagementSystem.Models;

public partial class OrderStatusHistory
{
    public int HistoryId { get; set; }

    public int OrderId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public int UpdatedBy { get; set; }

    public string? Remarks { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ApplicationUser UpdatedByNavigation { get; set; } = null!;
}
