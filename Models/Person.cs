using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Order_Application.Models
{
    public class Person : Customer
    {
        [Required, MaxLength(20)]
        public string NationalId { get; set; }

        public override void Print()
        {
            Console.WriteLine($"[Person] Id={Id}, Name={Name}, Phone={Phone}, NationalId={NationalId}");
        }
    }
}
