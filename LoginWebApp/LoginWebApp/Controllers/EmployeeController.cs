using LoginWebApp.Data;
using LoginWebApp.Dtos;
using LoginWebApp.GenericResponses;
using LoginWebApp.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginWebApp.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService _employeeService) : ControllerBase
    {
        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult>GetAllEmployees()
        {
            try
            {
                var result = await _employeeService.GetEmployeeAsync();
                if(result.Item2.Any())
                {
                    return Ok(ResponseResult<List<EmployeeDto>>.Sucess(result.Item2, "Employees Data Found"));
                }
                return Ok(ResponseResult<List<EmployeeDto>>.Fail(null, "No Records Avalivle!!"));
            } 
            catch(Exception)
            {
                throw;
            }
        }
        [HttpPost("CreateNewEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody]EmployeeDto employeeDto)
        {
            try
            {
                var result = await _employeeService.CreateEmployee(employeeDto);
                if(result.Item1==0)
                {
                    return Ok(ResponseResult<string>.Fail(null, result.Item2));
                }
                return Ok(ResponseResult<string>.Sucess(null, result.Item2));
            }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpPut("UpdateEmployeeData")]
        public async Task<IActionResult> UpdateEmployeeData([FromBody] EmployeeDto employeeDto)
        {
            try
            {
                var result = await _employeeService.UpdateEmployee(employeeDto);
                if(result.Item1==0)
                {
                    return Ok(ResponseResult<string>.Fail(null, result.Item2));
                }
                return Ok(ResponseResult<string>.Sucess(null, result.Item2));
            }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpDelete("RemoveEmployee")]
        public async Task<IActionResult> DeleteEmployeeData(Guid id)
        {
            try
            {
                var result = await _employeeService.DeleteEmployeeData(id);
                if(result.Item1==0)
                {
                    return Ok(ResponseResult<string>.Fail(null, result.Item2));
                }
                return Ok(ResponseResult<string>.Sucess(null, result.Item2));
                    }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpGet("Employee/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute]Guid id)
        {
            try
            {
                var result = await _employeeService.GetEmployeeById(id);
                if(result.Item1==0)
                {
                    return Ok(ResponseResult<string>.Fail(null,"Employee Not Found" ));
                }
                return Ok(ResponseResult<EmployeeDto>.Sucess(result.Item2,"Employee Found"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

    }
}
