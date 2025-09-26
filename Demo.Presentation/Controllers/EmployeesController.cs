using Demo.BusinessLogic.DataTransferObjects.Employees;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.Employees;
using Demo.Presentation.ViewModels.Employees;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentServices _departmentService;
        private readonly ILogger<EmployeesController> _logger;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(
            IEmployeeService employeeService,
            IDepartmentServices departmentService,
            ILogger<EmployeesController> logger,
            IWebHostEnvironment env)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _logger = logger;
            _env = env;
        }

        public IActionResult Index(string? EmployeeSearchName)
        {
            var employees = _employeeService.GetAllEmployees(EmployeeSearchName);
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeViewModel employeeVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                   

                    var employeeDto = new CreatedEmployeeDto
                    {
                        Name = employeeVM.Name,
                        Address = employeeVM.Address,
                        Age = employeeVM.Age,
                        Email = employeeVM.Email,
                        PhoneNumber = employeeVM.PhoneNumber,
                        Salary = employeeVM.Salary,
                        IsActive = employeeVM.IsActive,
                        HiringDate = employeeVM.HiringDate,
                        Gender = employeeVM.Gender,
                        DepartmentId = employeeVM.DepartmentId,
                        Image = employeeVM.Image,
                    };

                    var result = _employeeService.CreateEmployee(employeeDto);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Can't create employee right now.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating employee: {Message}", ex.Message);
                    if (_env.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An error occurred.");
                    }
                }
            }
            return View(employeeVM);
        }

        public IActionResult Details(int? id)
        {
            if (id is null || id <= 0)
            {
                return BadRequest();
            }
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id is null) return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null) return NotFound();

            _logger.LogInformation("Loading departments for Edit: {@Departments}", _departmentService.GetAllDepartments());

            return View(new EmployeeViewModel
            {
                Id = employee.Id,
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                HiringDate = DateTime.SpecifyKind(employee.HiringDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified),
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                DepartmentId = employee.DepartmentId
            });
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, EmployeeViewModel employeeVM)
        {
            if (id is null) return BadRequest();

            _logger.LogInformation("Edit attempt for ID {Id}, Model: {@EmployeeVM}", id, employeeVM);

            if (ModelState.IsValid)
            {
                try
                {
                   

                    var employeeDto = new UpdatedEmployeeDto
                    {
                        Id = id.Value,
                        Name = employeeVM.Name,
                        Address = employeeVM.Address,
                        Age = employeeVM.Age,
                        Email = employeeVM.Email,
                        PhoneNumber = employeeVM.PhoneNumber,
                        Salary = employeeVM.Salary,
                        IsActive = employeeVM.IsActive,
                        HiringDate = employeeVM.HiringDate,
                        Gender = employeeVM.Gender,
                        EmployeeType = employeeVM.EmployeeType,
                        DepartmentId = employeeVM.DepartmentId
                    };

                    _logger.LogInformation("Sending to UpdateEmployee: {@EmployeeDto}", employeeDto);

                    var result = _employeeService.UpdateEmployee(employeeDto);
                    _logger.LogInformation("Update result for ID {Id}: {Result}", id, result);

                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee is not updated. Please check if the Department ID is valid or contact support.");
                        _logger.LogWarning("Update failed for ID {Id}. Result: {Result}", id, result);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating employee ID {Id}: {Message}", id, ex.Message);
                    if (_env.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An error occurred while updating the employee.");
                    }
                    _logger.LogInformation("EmployeeDto at failure: {@EmployeeDto}", employeeVM);
                }
            }
            else
            {
                _logger.LogWarning("Model state invalid for ID {Id}, Errors: {@Errors}", id, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            }
            return View(employeeVM);
        }

        [HttpPost]
        public IActionResult Delete([FromRoute] int? id)
        {
            if (id is null) return BadRequest();

            try
            {
                var result = _employeeService.DeleteEmployee(id.Value);
                if (result)
                    return RedirectToAction(nameof(Index));
                else
                    _logger.LogError("Employee can't be deleted");
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, ex.Message);
                else
                    _logger.LogError(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}