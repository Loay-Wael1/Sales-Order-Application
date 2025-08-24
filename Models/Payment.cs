using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sales_Order_Application.Models
{
    public abstract class Payment
    {
        [Key]
        public int Id { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public decimal Amount { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }
    }

    public class CashPayment : Payment
    {
        public string Receiver { get; set; }
    }

    public class CreditPayment : Payment
    {
        public string CardNumber { get; set; }
        public string CardHolder { get; set; }
    }

    public class CheckPayment : Payment
    {
        public string BankName { get; set; }
        public string CheckNumber { get; set; }
    }
}
