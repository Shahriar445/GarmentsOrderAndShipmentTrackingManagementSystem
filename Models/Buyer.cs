using System;
using System.Collections.Generic;

namespace GarmentsOrderAndShipmentTrackingManagementSystem.Models;

public partial class Buyer
{
    public int BuyerId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string ContactPerson { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Address { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; } = new List<ApplicationUser>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
