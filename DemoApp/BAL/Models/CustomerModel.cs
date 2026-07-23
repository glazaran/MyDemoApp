namespace DemoApp.BAL.Models
{
    public class CustomerModel : Model
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public int CustomerTypeID { get; set; }
        public string CustomerTypeDescription { get; set; }
    }
}