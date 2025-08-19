using Azure;
using MedicaiFacility.BusinessObject;
using MedicaiFacility.BusinessObject.Pagination;
using MedicaiFacility.DataAccess.IRepostory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicaiFacility.DataAccess
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _Context;
        public DepartmentRepository(AppDbContext context)
        {
            _Context = context;
        }
        public List<Department> GetAllDepartment()
        {
            return _Context.Departments
                //.OrderByDescending(d => d.DepartmentId)
                .ToList();
        }
        public Department FindById(int id)
        {
            return _Context.Departments.Find(id);
        }

        public void AddDepartment(Department department)
        {
            _Context.Departments.Add(department);
            _Context.SaveChanges();
        }

        public void UpdateDepartment(Department department)
        {
            _Context.Departments.Update(department);
            _Context.SaveChanges();
        }

        public void DeleteDepartment(int id)
        {
            var department = _Context.Departments.Find(id);
            if (department == null)
            {
                throw new InvalidOperationException($"Department with ID {id} not found.");
            }

            
            department.IsActive = false;
            _Context.Departments.Update(department);
            _Context.SaveChanges();
        }

        public (List<Department>, int totalItem) FindAllWithPagination(int pg, int pageSize)
        {
            var query = _Context.Departments;

            int totalItem = query.Count();
            var data = query
                .Skip((pg - 1) * pageSize) 
                .Take(pageSize) 
                .ToList();

            return (data, totalItem);
        }

        public (List<Department>, int totalItem) SearchAndFilter(string searchTerm, string filterBy, bool? isActive, int pg, int pageSize)
        {
            var query = _Context.Departments.AsQueryable();

            // Apply search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(d => 
                    d.DepartmentName.Contains(searchTerm) || 
                    d.Description.Contains(searchTerm));
            }

            // Apply filters
            if (isActive.HasValue)
            {
                query = query.Where(d => d.IsActive == isActive.Value);
            }

            if (!string.IsNullOrEmpty(filterBy))
            {
                switch (filterBy.ToLower())
                {
                    case "name":
                        query = query.OrderBy(d => d.DepartmentName);
                        break;
                    case "name_desc":
                        query = query.OrderByDescending(d => d.DepartmentName);
                        break;
                    case "id":
                        query = query.OrderBy(d => d.DepartmentId);
                        break;
                    case "id_desc":
                        query = query.OrderByDescending(d => d.DepartmentId);
                        break;
                    default:
                        query = query.OrderBy(d => d.DepartmentId);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(d => d.DepartmentId);
            }

            int totalItem = query.Count();
            var data = query
                .Skip((pg - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (data, totalItem);
        }
    }
}
