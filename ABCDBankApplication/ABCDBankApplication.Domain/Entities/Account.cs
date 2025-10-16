using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCDBankApplication.Domain.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public string ?AccountNo { get; set; }

        [ForeignKey ("Customerid")]
        public Customer customer { get; set; }
        public int? Customerid { get; set; }

        [ForeignKey("Productid")]
        public Product product { get; set; }
        public int? Productid { get; set; }

    }
}
