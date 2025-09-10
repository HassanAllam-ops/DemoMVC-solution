using DemoMVC.BusinessLogic.DataTransferObjects;
using DocumentFormat.OpenXml.Bibliography;

namespace DemoMVC.BusinessLogic.Factories
{
    internal static class DepartmentFactoryHelpers
    {

        public static Department ToEntity(this UpdatedDepartmentDto departmentDto)
        {
            return new Department()
            {
                Id = departmentDto.Id,
                Name = departmentDto.Name,
                Code = departmentDto.Code,
                Description = departmentDto.Description,
                CreatedOn = departmentDto.DateOfCreation.ToDateTime(new TimeOnly())
            };
        }
    }
}