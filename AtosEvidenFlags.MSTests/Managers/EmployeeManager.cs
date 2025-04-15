using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.MSTests;

public class EmployeeManager : IEmployeeManager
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
                Admin = true,
            },
            new WerknemersModel
            {
                WerknemerId = 2,
                Werknemer = "Alice Smith",
                Ondergetekende = "Bob Smith",
                Password = "password456",
                Admin = false,
            },
            new WerknemersModel
            {
                WerknemerId = 3,
                Werknemer = "Bob Johnson",
                Ondergetekende = "Carol Johnson",
                Password = "password789",
                Admin = true,
            },
        };
    }

    public WerknemersModel? GetEmployeeById(int employeeId)
    {
        var model = employees.FirstOrDefault(e => e.WerknemerId == employeeId);

        return model;
    }
}
