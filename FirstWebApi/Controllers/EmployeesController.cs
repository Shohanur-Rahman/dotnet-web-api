using FirstWebApi.Data;
using FirstWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FirstWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        // GET: api/<EmployeesController>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<Employee>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>),StatusCodes.Status500InternalServerError)]
        public IActionResult Get()
        {
            try
            {
                var employees = DataProvider.Employees;
                return Ok(ApiResponse<List<Employee>>.SuccessResponse(employees, "Employees retrived successfuly."));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<string>.FailureResponse("An error occured while retriving eployees"));
            }
        }

        // GET api/<EmployeesController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<Employee>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public IActionResult Get(int id)
        {
            try
            {
                var employee = DataProvider.Employees.FirstOrDefault(e => e.Id == id);
                if (employee == null)
                {
                    return NotFound(ApiResponse<string>.FailureResponse($"Employee with id {id} not found"));
                }
                return Ok(ApiResponse<Employee>.SuccessResponse(employee, "Employee retrive successfully."));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<string>.FailureResponse("An error occured while retriving eployees"));
            }
        }

        // POST api/<EmployeesController>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<Employee>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public IActionResult Post([FromBody] Employee model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                return BadRequest(ApiResponse<string>.FailureResponse(errors));
            }
                
            try
            {
                model.Id = DataProvider.Employees.Max(e => e.Id) + 1;
                DataProvider.Employees.Add(model);
                return CreatedAtAction(nameof(Get), new { id = model.Id }, ApiResponse<Employee>.SuccessResponse(model, "Employee created successfully."));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<string>.FailureResponse("An error occured while retriving eployees"));
            }
        }

        // PUT api/<EmployeesController>/5
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<Employee>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public IActionResult Put(int id, [FromBody] Employee model)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var existingEmployee = DataProvider.Employees.FirstOrDefault(e => e.Id == id);
                if (existingEmployee == null)
                {
                    return NotFound($"Employee with id {id} not found");
                }
                existingEmployee.Name = model.Name;
                existingEmployee.Email = model.Email;
                existingEmployee.Position = model.Position;
                existingEmployee.Age = model.Age;
                existingEmployee.Salary = model.Salary;
                existingEmployee.PhotoPath = model.PhotoPath;
                return Ok(ApiResponse<Employee>.SuccessResponse(existingEmployee, "Employee updated successfully."));
                //return Ok(existingEmployee);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<string>.FailureResponse("An error occured while retriving eployees"));
            }
        }

        // DELETE api/<EmployeesController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType( typeof(ApiResponse<Employee?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public IActionResult Delete(int id)
        {
            if(id <= 0)
                return BadRequest(ApiResponse<string>.FailureResponse($"Invalid employee id {id}") );

            try
            {
                var existingEmployee = DataProvider.Employees.FirstOrDefault(e => e.Id == id);
                if (existingEmployee == null)
                {
                    return NotFound(ApiResponse<string>.FailureResponse($"Employee with id {id} not found"));
                }
                DataProvider.Employees.Remove(existingEmployee);
                return Ok(ApiResponse<Employee?>.SuccessResponse(null, "Employee deleted successfully."));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<string>.FailureResponse("An error occured while retriving eployees"));
            }
        }
    }
}
