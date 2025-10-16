using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABCDBankApplication.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        [Column("customer_fname")]
        public string? FirstName { get; set; }
        [Column("customer_lname")]
        public string? LastName { get; set; }
        public string? Address { get; set; }
        [Column("phone_no")]
        public long PhoneNo { get; set; }
        [Column("adhar_no")]
        public long AdharNo { get; set; }
        public string? Email { get; set; }


    }
}
