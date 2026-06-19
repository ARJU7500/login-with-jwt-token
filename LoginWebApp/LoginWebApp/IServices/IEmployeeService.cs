using LoginWebApp.Dtos;

namespace LoginWebApp.IServices
{
    public interface IEmployeeService
    {
        Task<Tuple<int, List<EmployeeDto>>> GetEmployeeAsync();
        Task<Tuple<int, string>> CreateEmployee(EmployeeDto _employeeDto);
        Task<Tuple<int, string>> UpdateEmployee(EmployeeDto employeeDto);
        Task<Tuple<int, string>> DeleteEmployeeData(Guid id);
        Task<Tuple<int, EmployeeDto>> GetEmployeeById(Guid Id);
    }
}
