namespace AtosEvidenFlags.BLL.Interfaces
{
   using AtosEvidenFlags.DAL.Models;
    public interface IEmployeeService
    {
        Task CreateEmployeeAsync(
            int WerknemerId,
            string Werknemer,
            string Ondergetekende,
            string Password,
            bool Admin
        );
        
        Task<WerknemersModel> GetEmployeeAsync(int employeeId);
        Task<WerknemersModel> GetEmployeeAsync(string employeeEmail);
        Task<IEnumerable<WerknemersModel>> GetAllEmployeesAsync();
        Task<bool> CreateEmployeeAsync(WerknemersModel employee);
        Task<bool> UpdateEmployeeAsync(WerknemersModel employee);
        Task<bool> DeleteEmployeeAsync(int employeeId);
        Task<WerknemersModel> GetEmployeeInfo(WerknemersModel employee);
    }
}