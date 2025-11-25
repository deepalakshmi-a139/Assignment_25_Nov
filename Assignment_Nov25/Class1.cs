using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment.HR;

namespace Assignment.HR
{
    public class MockEmployeeDataReader : IEmployeeDataReader
    {
        public EmployeeRecord GetEmployeeRecord(int employeeId)
        {
            switch (employeeId)
            {
                case 101:
                    return new EmployeeRecord { Id = 101, Name = "Alice", Role = "Developer", IsVeteran = false };
                case 102:
                    return new EmployeeRecord { Id = 102, Name = "Bob", Role = "Manager", IsVeteran = true };
                case 103:
                    return new EmployeeRecord { Id = 103, Name = "Charlie", Role = "Intern", IsVeteran = false };
                default:
                    return new EmployeeRecord { Id = employeeId, Name = "Unknown", Role = "Other", IsVeteran = false };
            }
        }
    }
}



