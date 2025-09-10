using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoMVC.BusinessLogic.DataTransferObjects;w
using DemoMVC.BusinessLogic.Factories;
using DemoMVC.DataAccess.Models;
using DemoMVC.DataAccess.Repositories;
using DocumentFormat.OpenXml.Bibliography;


namespace DemoMVC.BusinessLogic.Services
{
    public class DepartmentServices : IDepartmentServices
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentServices(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public IEnumerable<DepartmentDto> GetAllDepatments()
        {
            var depatments = _departmentRepository.GetAll();
            var DepartmentsToReturn = depatments.Select(D => D.ToDepartmentDto());

            return DepartmentsToReturn;
        }

        public DepartmentsDetailsDto? GetDepartmentById(int id)
        {
            var department = _departmentRepository.GetById(id);
            // Manual Mapping
            ///if (department == null)
            ///{
            ///    return null;
            ///}
            ///else
            ///{
            ///    return new DepartmentDetailsDto()
            ///    {
            ///        Id = department.Id,
            ///        Name = department.Name,
            ///        Code = department.Code,
            ///        Description = department.Description,
            ///        CreatedBy = department.CreatedBy,
            ///        DateOfCreation = DateOnly.FromDateTime(department.CreatedOn ?? DateTime.Now),
            ///        LastModifiedBy = department.LastModifiedBy,
            ///        IsDeleted = department.IsDeleted
            ///    };
            /// 
            ///} 
            ///

            // Constructor Mapping
            //return department == null ? null : new DepartmentDetailsDto(department);
            return department == null ? null : department.ToDepartmentDetailsDto();
        }

        public int AddDepartment(CreatedDepartmentDto departmentDto)
        {
            return _departmentRepository.Add(departmentDto.ToEntity());
        }

        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            return _departmentRepository.Update(departmentDto.ToEntity());
        }

        public bool DeleteDepartment(int id)
        {
            var department = _departmentRepository.GetById(id);
            if (department == null)
            {
                return false;
            }
            else
            {
                var result = _departmentRepository.Remove(department);
                return result > 0 ? true : false;
            }

        }
    }
}
