using LoginRegisterAPI.Data;
using LoginRegisterAPI.DTOs;
using LoginRegisterAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginRegisterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context)
        {
               _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _context.Employees.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                EmailId = e.EmailId,
                Mobile = e.Mobile,
                Dob = e.Dob,
                Gender = e.Gender,
                Address = e.Address
            })
            .ToListAsync();

            return Ok(employees);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            var response = new EmployeeResponseDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                EmailId = employee.EmailId,
                Mobile = employee.Mobile,
                Dob = employee.Dob,
                Gender = employee.Gender,
                Address = employee.Address
            };
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailId = dto.EmailId,
                Mobile = dto.Mobile,
                Dob = dto.Dob,
                Gender = dto.Gender,
                Address = dto.Address
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Employee Saved Successfully",
                Data = employee
            });

           
                
        }

     
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EmployeeUpdateDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            //employee.EmailId = dto.EmailId;
            employee.Mobile = dto.Mobile;
            //employee.Dob = dto.Dob;
            employee.Gender = dto.Gender;
            employee.Address = dto.Address;

            await _context.SaveChangesAsync();

            //return Ok(employee);
            return Ok(new
            {
                Message = "Employee Updated Successfully",
                Data = employee
            });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Employee deleted successfully."
            });
        }
    }
}
