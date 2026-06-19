using LoginWebApp.Data;
using LoginWebApp.Dtos;
using LoginWebApp.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginWebApp.Services
{
    public class EmployeeService(AppDbContext _appDbContext) : IEmployeeService
    {
        public async Task<Tuple<int, List<EmployeeDto>>> GetEmployeeAsync()
        {
            try
            {
                return new Tuple<int, List<EmployeeDto>>(1, await _appDbContext.employees.AsNoTracking().Select(x => new EmployeeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CreatedDate = x.CreatedDate,
                    LastModificationDate = x.LastModificationDate,
                    DOB = x.DOB,
                    Postion = x.Postion,
                    Department = x.Department,
                    EmailAddress = x.EmailAddress
                }).ToListAsync());
            }
            catch(Exception)
            {
                throw;
            }

        }
        public async Task<Tuple<int,string>> CreateEmployee(EmployeeDto _employeeDto)
        {
            try
            {
                var exitsEmployee = await _appDbContext.employees.AnyAsync(x => x.EmailAddress == _employeeDto.EmailAddress);
                if (exitsEmployee)
                {
                    return new Tuple<int, string>(0, "Employee already exits with Email Id, please use uniq mail id.");
                }
                await _appDbContext.employees.AddAsync(new Entites.Employee
                {
                    Id= Guid.NewGuid(),
                    Name= _employeeDto.Name,
                    CreatedDate= DateTime.Now,
                    LastModificationDate= null,
                    DOB=_employeeDto.DOB,
                    Postion= _employeeDto.Postion,
                    Department= _employeeDto.Department,
                    EmailAddress= _employeeDto.EmailAddress
                });
                await _appDbContext.SaveChangesAsync();
                return new Tuple<int, string>(1, "Employee data Save Sucessfullly created!!");
            }
            catch(Exception)
            {
                throw;
            }
        }
        public async Task<Tuple<int,string>> UpdateEmployee(EmployeeDto employeeDto)
        {
            try
            {
                if (employeeDto == null)
                {
                    return new Tuple<int, string>(0, "please fill all details");
                }
                var exitingEmp = await _appDbContext.employees.FirstOrDefaultAsync(x => x.EmailAddress == employeeDto.EmailAddress);
                if(exitingEmp ==null)
                {
                    return new Tuple<int, string>(0, "Employee does Not Exits.");
                }
                exitingEmp.Name = string.IsNullOrWhiteSpace(employeeDto.Name) ? exitingEmp.Name:employeeDto.Name;
                exitingEmp.LastModificationDate = DateTime.Now;
                exitingEmp.DOB = employeeDto.DOB ?? exitingEmp.DOB;
                exitingEmp.Postion = string.IsNullOrWhiteSpace(employeeDto.Postion)? exitingEmp.Postion: employeeDto.Postion;
                exitingEmp.Department = string.IsNullOrWhiteSpace(employeeDto.Department) ? exitingEmp.Department : employeeDto.Department;
                exitingEmp.EmailAddress = string.IsNullOrWhiteSpace(employeeDto.EmailAddress) ? exitingEmp.EmailAddress : employeeDto.EmailAddress;
                _appDbContext.employees.Update(exitingEmp);
                await _appDbContext.SaveChangesAsync();
                return new Tuple<int, string>(1,"Employee Data Updated Sucessfully");

            }
            catch(Exception)
            {
                throw;
            }
        }
        public async Task<Tuple<int,string>> DeleteEmployeeData(Guid id)
        {
            var data = await _appDbContext.employees.FirstOrDefaultAsync(x => x.Id == id);
            if(data==null)
            {
                return new Tuple<int, string>(0, "Employee not Exitis With Email Id");
            }
            _appDbContext.employees.Remove(data);
            await _appDbContext.SaveChangesAsync();
            return new Tuple<int, string>(1, "Employee Data Remove SucessFully");
        }
        public async Task<Tuple<int,EmployeeDto>> GetEmployeeById(Guid Id)
        {
            try
            {
                var data = await _appDbContext.employees.AsNoTracking().Select(x => new EmployeeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CreatedDate = x.CreatedDate,
                    LastModificationDate = x.LastModificationDate,
                    DOB = x.DOB,
                    Postion = x.Postion,
                    Department = x.Department,
                    EmailAddress = x.EmailAddress
                }).FirstOrDefaultAsync(x => x.Id == Id);
                if(data==null)
                {
                    return new Tuple<int, EmployeeDto>(0, null);
                }
                return new Tuple<int, EmployeeDto>(1, data);
            }
            catch(Exception)
            {
                throw;
            }
        }
    }
}
