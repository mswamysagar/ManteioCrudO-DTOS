using AutoMapper;
using ManteioCrudOper.DTO.EmployeeDto;
using ManteioCrudOper.Models;
using ManteioCrudOper.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ManteioCrudOper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmpService _service;

        private readonly IMapper _mapper;
        public EmployeeController(IEmpService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var emp_obj = _service.GetByEmpId(id);

            if (emp_obj == null)
            {
                return NotFound("Employee not Found.");
            }
            return Ok(_mapper.Map<EmployeeReadDtos>(emp_obj));
        }

        [HttpPost]

        public IActionResult Create([FromBody] EmployeeCreateDtos createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var employee = _mapper.Map<EmployeeModel>(createDto);

            var createdEmp = _service.Create(employee);

            var empReadDto = _mapper.Map<EmployeeReadDtos>(createdEmp);

            return CreatedAtAction(nameof(GetById), new { id = createdEmp.EmployeeId }, empReadDto);
        }

        [HttpPut("deactivate/{id}")]
        public IActionResult Deactivate(int id)
        {
            _service.SoftDel(id);
            return Ok("Employee Deactivate SUccessfully.");
        }
        [HttpPut]
        public IActionResult UpdateEmp(int id,[FromBody] EmployeeUpdateDtos updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingEmp = _service.GetByEmpId(id);
            if (existingEmp == null)
                return NotFound("EMployee Not Found.");

            _mapper.Map(updateDto, existingEmp);
            _service.Update(existingEmp);
            return NoContent();
        }
    }
}
