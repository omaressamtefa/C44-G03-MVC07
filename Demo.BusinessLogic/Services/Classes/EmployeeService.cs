using AutoMapper;
using Demo.BusinessLogic.DataTransferObjects.Employees;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.Employees;
using Demo.DataAccess.Repositories.Employees;
using Demo.DataAccess.Repositories.UoW;
using System;

namespace Demo.BusinessLogic.Services.Classes
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork; // Fixed typo
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public EmployeeService(IUnitOfWork unitOfWork, IMapper mapper,IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _attachmentService = attachmentService;
        }

        public IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName, bool withTracking = false)
        {
            IEnumerable<Employee> employees;
            if (string.IsNullOrWhiteSpace(EmployeeSearchName))
            {
                employees = _unitOfWork.EmployeeRepository.GetAll(withTracking); 
            }
            else
            {
                 employees = _unitOfWork.EmployeeRepository.GetAll(E=>E.Name.ToLower().Contains(EmployeeSearchName.ToLower()));    
            }
           
        
            var employeesToreturn = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
            return employeesToreturn;
        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {   
            var employee = _unitOfWork.EmployeeRepository.GetById(id);
            return employee == null ? null : _mapper.Map<Employee, EmployeeDetailsDto>(employee);
        }

        public int CreateEmployee(CreatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<Employee>(employeeDto);
            if (employeeDto.Image is not null) 
            {
              employee.ImageName=  _attachmentService.Upload(employeeDto.Image, "Images");
            }
               
            
            _unitOfWork.EmployeeRepository.Add(employee);
            return _unitOfWork.SaveChanges();
        }

        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            if (employeeDto == null) throw new ArgumentNullException(nameof(employeeDto));
            var employee = _unitOfWork.EmployeeRepository.GetById(employeeDto.Id);
            if (employee == null) return 0;

            _mapper.Map(employeeDto, employee); // Map onto existing entity
             _unitOfWork.EmployeeRepository.Update(employee);
            return _unitOfWork.SaveChanges();

        }

        public bool DeleteEmployee(int id)
        {
            var employee = _unitOfWork.EmployeeRepository.GetById(id);
            if (employee == null) return false;

            employee.IsDeleted = true;
            _unitOfWork.EmployeeRepository.Update(employee);
            var result = _unitOfWork.SaveChanges();
            return result > 0;
        }
    }
}