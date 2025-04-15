using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;

public interface IEmployeeManager
{
    WerknemersModel GetEmployeeById(int employeeId);
}
