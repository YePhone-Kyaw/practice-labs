namespace CustomerBusinessLogics
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } 
        public string PhoneNumber { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal BillAmount { get; set; }
        public bool IsDeleted { get; set; }
        public Customer()
        {
            CustomerName = "";
            PhoneNumber = "";
            ProductId = 0;
            ProductName = "";
            BillAmount = 0;
        }
        public bool Validate()
        {
            if (CustomerName.Length == 0)
            {
                throw new Exception("Customer Name is required!");  
            }
            if (PhoneNumber.Length == 0)
            {
                throw new Exception("Phone Number is required!");
            }
            if (ProductId == 0)
            {
                throw new Exception("Product Name is required!");
            }
            if (BillAmount <= 0)
            {
                throw new Exception("Bill Amount must be greater than zero!");
            }
            return true;
        }
    }
}
