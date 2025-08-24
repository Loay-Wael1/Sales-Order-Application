using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Sales_Order_Application.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }
        [Required]
        public int PaymentId { get; set; }
        public Payment Payment { get; set; }

        public static Transaction operator +(Transaction transaction, Payment payment)
        {
            if (transaction.OrderId != payment.OrderId)
                throw new InvalidOperationException("Payment must belong to the same Order");

            transaction.Payment = payment;
            return transaction;
        }


        public override string ToString()
        {
            return $"Transaction [Id={Id}, OrderId={OrderId}, PaymentAmount={Payment?.Amount}]";
        }
    }
}
