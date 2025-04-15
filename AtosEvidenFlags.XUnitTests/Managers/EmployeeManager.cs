using AtosEvidenFlags.DAL.Models;

public class EmployeeManager
{
    public List<WerknemersModel> employees;

    public EmployeeManager()
    {
        employees = new List<WerknemersModel>
        {
            new WerknemersModel
            {
                WerknemerId = 1,
                Werknemer = "John Doe",
                Ondergetekende = "Jane Doe",
                Password = "password123",
                Admin = true
            },
            new WerknemersModel
            {
                WerknemerId = 2,x
                Werknemer = "Alice Smith",
                Ondergetekende = "Bob Smith",
                Password = "password456",
                Admin = false
            },
            new WerknemersModel
            {
                WerknemerId = 3,
                Werknemer = "Charlie Brown",
                Ondergetekende = "David Brown",
                Password = "password789",
                Admin = true
            }
        };
    }
    public WerknemersModel GetEmployeeById(int employeeId)
    {
        return employees.FirstOrDefault(e => e.WerknemerId == employeeId);
    }
}
