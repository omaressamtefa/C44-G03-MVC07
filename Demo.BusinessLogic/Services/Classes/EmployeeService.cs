using AutoMapper;
using Demo.BusinessLogic.DataTransferObjects.Employees;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.Employees;
using Demo.DataAccess.Repositories.Employees;
using System;

namespace Demo.BusinessLogic.Services.Classes
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmpolyeeRepository _employeeRepository; // Fixed typo
        private readonly IMapper _mapper;

        public EmployeeService(IEmpolyeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName, bool withTracking = false)
        {
            IEnumerable<Employee> employees;
            if (string.IsNullOrWhiteSpace(EmployeeSearchName))
            {
                employees = _employeeRepository.GetAll(withTracking); 
            }
            else
            {
                 employees = _employeeRepository.GetAll(E=>E.Name.ToLower().Contains(EmployeeSearchName.ToLower()));    
            }
           
        
            var employeesToreturn = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
            return employeesToreturn;
        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {   
            var employee = _employeeRepository.GetById(id);
            return employee == null ? null : _mapper.Map<Employee, EmployeeDetailsDto>(employee);
        }

        public int CreateEmployee(CreatedEmployeeDto employeeDto)
        {
            if (employeeDto == null) throw new ArgumentNullException(nameof(employeeDto));
            var employee = _mapper.Map<Employee>(employeeDto);
            return _employeeRepository.Add(employee);
        }

        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            if (employeeDto == null) throw new ArgumentNullException(nameof(employeeDto));
            var employee = _employeeRepository.GetById(employeeDto.Id);
            if (employee == null) return 0;

            _mapper.Map(employeeDto, employee); // Map onto existing entity
            return _employeeRepository.Update(employee);
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _employeeRepository.GetById(id);
            if (employee == null) return false;

            employee.IsDeleted = true;
            var result = _employeeRepository.Update(employee);
            return result > 0;
        }
    }
}