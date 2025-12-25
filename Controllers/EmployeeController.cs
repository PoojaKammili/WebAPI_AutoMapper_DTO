using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using WebAPI_AutoMapper_DTO.ModelDTO;
using WebAPI_AutoMapper_DTO.Models;
using System.Reflection.Metadata.Ecma335;
namespace WebAPI_AutoMapper_DTO.Controllers
{
   
    public class EmployeeController : ControllerBase
    {
        static List<Employee> employees = new List<Employee>();
        static int Id = 1;

        private readonly IMapper _mapper;
        public EmployeeController(IMapper mapper) { _mapper = mapper; }
        //create
        public IActionResult Create(EmployeeDTO employeedto)
        {
            if (employees != null)
            {
                var emp = _mapper.Map<Employee>(employeedto);
                emp.Id = Id++;
                employees.Add(emp);
                return CreatedAtAction(nameof(GetById), new {Id = emp.Id }, emp);
            }
            else
            {
                return NotFound("No employee found");
            }
        }
        //readall
        public IActionResult GetAll()
        {
            if (!employees.Any())
            {
                return NotFound("No employee found");
            }
            else
            {
                return Ok(_mapper.Map<EmployeeDTO>(employees));
                
            }
        }
        //readbbyid
        public IActionResult GetById(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                var employee = _mapper.Map<EmployeeDTO>(emp);
                return Ok(employee);
            }
            else
            {
                return NotFound("No employee found");
            }
        }
        //update
        public IActionResult Update(int id,EmployeeDTO employeedto)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                _mapper.Map(employeedto,emp);
                return Ok(emp);
            }
            else
            {
                return NotFound("No employee found");
            }
        }
        //delete

        public IActionResult Delete(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                employees.Remove(emp);
                return NoContent();
            }
            else
            {
                return NotFound("No employee found");
            }
        }
    }
}
