using System;
using System.Collections.Generic;
using System.Text;

namespace Session_06.common
{
    enum genderenum
    {
        M,
        F
    }
    [Flags]
    enum securityPrivilege
    {
        guest = 1,
        Developer = 2,
        secretary = 4,
        DBA = 8,
    }
    class employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public securityPrivilege SecurityLevel { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public genderenum Gender { get; set; }


        // constructor
        public employee(int id, string name, securityPrivilege securityLevel, decimal salary, DateTime hireDate, string gender)
        {
            ID = id;
            Name = name;
            SecurityLevel = securityLevel;
            Salary = salary;
            HireDate = hireDate;
            if (Enum.TryParse(gender, true, out genderenum g))
            {
                Gender = g;
            }
            else throw new ArgumentException("Gender must be 'M' or 'F'.");


        }

        public override string ToString()
        {
            return String.Format(
                "Employee ID: {0}\nName: {1}\nSecurity Level: {2}\nSalary: {3:C}\nHire Date: {4}\nGender: {5}\n",
                ID,
                Name,
                SecurityLevel.ToString(),
                Salary,
                HireDate.ToShortDateString(),
                Gender
            );
        }

    }
}
