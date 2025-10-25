namespace Examination.Models.PaymentGetway
{
    public class paymentGetway
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public decimal Amount { get; set; }
        public string payment_id { get; set; } 
        public string OrderId { get; set; }
        public string signature { get; set; } 
        public long Mobile { get; set; }
    }
    public static class RazorPayConfig 
    { 
        public static string Merchant_Key { get; set; }
        public static string Merchant_ID { get; set; }
    }

}
