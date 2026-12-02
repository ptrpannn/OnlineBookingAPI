using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineBookingAPI.DataBase;
using OnlineBookingAPI.Models;
using OnlineBookingAPI.Models.Enteties;

namespace OnlineBookingAPI.Controllers
{
    //localhost:xxxx/api/employess
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContextParak dbContext;
        public EmployeesController(ApplicationDbContextParak dbContext)
        {
            this.dbContext = dbContext;
            
        }

        [HttpGet]
        public IActionResult GetAllEmployee()
        {
            var allEmployee = dbContext.employees.ToList();
            string parak = "parak";
            return Ok(allEmployee);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = dbContext.employees.Find(id);


            if(employee is null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]

        public IActionResult AddEmployee(AddEmployeedto addEmployeedto)
        {
            var employeemabantot = new Employee()
            {
                name = addEmployeedto.name,
                email = addEmployeedto.email,
                phone = addEmployeedto.phone, 

            };


            dbContext.employees.Add(employeemabantot);
            dbContext.SaveChanges();
            return Ok(employeemabantot);


        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = dbContext.employees.Find(id);
            if( employee is null)
            {
                return NotFound();
            }

            employee.name = updateEmployeeDto.name;
            employee.email = updateEmployeeDto.email;
            employee.phone = updateEmployeeDto.phone;

            dbContext.SaveChanges();
            return Ok(employee);    

            //this is coming from feat dev test
        }
        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employee = dbContext.employees.Find(id);
            if (employee is null)
            {
                return NotFound();
            }
            dbContext.employees.Remove(employee);
            dbContext.SaveChanges();
            //this is coming from deat Dev pracitce////////////

            return Ok();
        }

    }
}
