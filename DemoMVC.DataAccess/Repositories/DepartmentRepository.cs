using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoMVC.DataAccess.Data.Contexts;
using DemoMVC.DataAccess.Models;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.DataAccess.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        #region Note
        //private readonly ApplicationDbContext dbContext = new ApplicationDbContext();
        //// Assuming ApplicationDbContext is your DbContext class
        //// it is not a good practice to instantiate DbContext directly in repository
        //// better to use Dependency Injection to inject DbContext
        #endregion

        #region Primary Constructor
        //private readonly ApplicationDbContext _dbContext = dbContext;
        #endregion

        private readonly ApplicationDbContext _dbContext;

        // Constructor to inject ApplicationDbContext
        public DepartmentRepository(ApplicationDbContext dbContext) // 1. Injection
                                                                    // 2. Ask CLR For Creating Object of ApplicationDbContext
        {
            _dbContext = dbContext;
        }

        // CRUD operations for Department entity would go here

        // Get By Id
        public Department? GetById(int id)
        {
            var department = _dbContext.Depeartments.Find(id);
            return department;
        }

        // Get All
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return (IEnumerable<Department>)_dbContext.Depeartments.ToList();
            }
            else
            {
                return (IEnumerable<Department>)_dbContext.Depeartments.AsNoTracking().ToList();
            }
        }

        // Insert
        public int Add(Department department)
        {
            _dbContext.Depeartments.Add(department);
            return _dbContext.SaveChanges();
        }

        // Update
        public int Update(Department department)
        {
            _dbContext.Depeartments.Update(department);
            return _dbContext.SaveChanges();
        }

        // Remove
        public int Remove(Department department)
        {
            _dbContext.Depeartments.Remove(department);
            return _dbContext.SaveChanges();
        }
    }
}
