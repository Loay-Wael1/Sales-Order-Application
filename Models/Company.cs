using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sales_Order_Application.Models
{
    public class Company : Customer
    {
        [Required, MaxLength(50)]
        public string ContactPerson { get; set; }

        public override void Print()
        {
            Console.WriteLine($"[Company] Id={Id}, Name={Name}, Phone={Phone}, ContactPerson={ContactPerson}");
        }
    }
}






