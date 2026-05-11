using System;

namespace Practical_12.Models
{
    public class EmployeeV3
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public DateTime DOB { get; set; }

        public string MobileNumber { get; set; }

        public string Address { get; set; }

        public decimal Salary { get; set; }

        public int DesignationId { get; set; }

        public string DesignationName { get; set; }
    }
}