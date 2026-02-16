using Session_06.common;

namespace Session_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            employee[] EmpArr = new employee[3];

            // First Employee: DBA
            EmpArr[0] = new employee(
                101,
                "Ahmed Ali",
                securityPrivilege.DBA,
                15000,
                new DateTime(2023, 1, 10),
                "M"
            );

            // Second Employee: Guest
            EmpArr[1] = new employee(
                102,
                "Sara Hassan",
                securityPrivilege.guest,
                8000,
                new DateTime(2023, 2, 5),
                "F"
            );

            // Third Employee: Security Officer with full permissions
            EmpArr[2] = new employee(
                103,
                "Omar Samir",
                securityPrivilege.Developer | securityPrivilege.secretary | securityPrivilege.DBA | securityPrivilege.guest,
                20000,
                new DateTime(2022, 12, 1),
                "M"
            );

            // Print employee details
            foreach (var emp in EmpArr)
            {
                Console.WriteLine(emp.ToString());
            }
        }
    }
}
