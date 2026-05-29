using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Enums
{
    public enum OrderStatus
    {
        Draft,      // Shopping cart (not submitted)
        Pending,    // Submitted, waiting
        Completed,  // Delivered
        Finished,   // Processed
        Cancelled
    }
}
