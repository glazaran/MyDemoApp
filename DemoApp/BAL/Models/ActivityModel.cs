using System;

namespace DemoApp.BAL.Models
{
    public class ActivityModel : Model
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int ActivityTypeID { get; set; }
        public string ActivityTypeDescription { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
