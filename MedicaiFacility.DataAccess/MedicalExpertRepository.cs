using MedicaiFacility.BusinessObject;
using MedicaiFacility.DataAccess.IRepostory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MedicaiFacility.DataAccess
{
    public class MedicalExpertRepository : IMedicalExpertRepository
    {
        private readonly AppDbContext _context;
    
        public MedicalExpertRepository(AppDbContext context) { 
            _context = context; 
        }
        public async Task<MedicalExpert> getByIdAsync(int id)
        {
            return await _context.MedicalExperts
                .Include(x => x.MedicalExpertSchedules)
                .Include(x => x.Facility)
                .Include(x => x.Expert)
                .FirstOrDefaultAsync(x => x.ExpertId == id);
        }
        public List<MedicalExpert> GetAllMedicalExpert()
        {
            return _context.MedicalExperts
                  .Include(me => me.Expert)
                .Include(me => me.Facility)
                .Include(me => me.MedicalExpertSchedules)
                .ToList();
        }

       public void AddMedicalExpert(MedicalExpert medicalExpert)
        {
            _context.MedicalExperts.Add(medicalExpert);
          _context.SaveChanges();
        }

        public void UpdateMedicalExpert(MedicalExpert medicalExpert)
        {
            _context.MedicalExperts.Update(medicalExpert);
            _context.SaveChanges();
        }
        public void DeleteMedicalExpert(int id)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var medicalExpert = _context.MedicalExperts
                    .FirstOrDefault(me => me.ExpertId == id);

                if (medicalExpert == null)
                {
                    throw new InvalidOperationException($"MedicalExpert with ID {id} not found.");
                }

                var user = _context.Users
                    .FirstOrDefault(u => u.UserId == id);

                if (user == null)
                {
                    throw new InvalidOperationException($"User with ID {id} not found.");
                }

                user.Status = false;
                _context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception($"Failed to delete medicalExpert and update associated experts: {ex.Message}", ex);
            }
        }
        public MedicalExpert getById(int id)
        {
            return _context.MedicalExperts
                .Include(x => x.Facility)
                .Include(x => x.Expert)
                .Include(x => x.MedicalExpertSchedules)
                .FirstOrDefault(x => x.ExpertId == id);
        }

        public void Add(MedicalExpert medicalExpert)
        {
            Console.WriteLine($"Adding MedicalExpert with ExpertId: {medicalExpert.ExpertId}");
            try
            {
                _context.MedicalExperts.Add(medicalExpert);
                _context.SaveChanges();
                Console.WriteLine($"MedicalExpert saved to database with ExpertId: {medicalExpert.ExpertId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving MedicalExpert: {ex.Message} - InnerException: {ex.InnerException?.Message}");
                throw;
            }
        }

        public IEnumerable<MedicalExpert> GetAllMedicalExperts()
        {
            var experts = _context.MedicalExperts
                .Include(x => x.Facility)
                .Include(x => x.Expert)
                .Include(x => x.MedicalExpertSchedules)
                .ToList();
          
            return experts;
        }

        public void Update(MedicalExpert medicalExpert)
        {
            var existingMedicalExpert = _context.MedicalExperts.FirstOrDefault(x => x.ExpertId == medicalExpert.ExpertId);
            if (existingMedicalExpert == null)
            {
                throw new Exception("Medical Expert not found!");
            }

            existingMedicalExpert.Specialization = medicalExpert.Specialization;
            existingMedicalExpert.ExperienceYears = medicalExpert.ExperienceYears;
            existingMedicalExpert.Department = medicalExpert.Department;
            existingMedicalExpert.PriceBooking = medicalExpert.PriceBooking;
            existingMedicalExpert.FacilityId = medicalExpert.FacilityId;

            _context.Entry(existingMedicalExpert).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var medicalExpert = _context.MedicalExperts
                        .Include(x => x.Expert)
                        .FirstOrDefault(x => x.ExpertId == id);

                    if (medicalExpert == null)
                    {
                        transaction.Rollback();
                        return;
                    }

                    if (medicalExpert.Expert != null)
                    {
                        medicalExpert.Expert = null;
                        _context.Entry(medicalExpert.Expert).State = EntityState.Modified;
                    }

                    _context.MedicalExperts.Remove(medicalExpert);
                    _context.SaveChanges();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception($"Failed to delete medical expert with ID {id}: {ex.Message}", ex);
                }
            }
        }

        public void AddMedicalExpertSchedule(MedicalExpertSchedule schedule)
        {
            Console.WriteLine($"Attempting to add schedule: ExpertId={schedule.ExpertId}, Day={schedule.DayOfWeek}");
            try
            {
                _context.MedicalExpertSchedules.Add(schedule);
                _context.SaveChanges();
                Console.WriteLine($"Schedule saved successfully with ScheduleId: {schedule.ScheduleId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving schedule: {ex.Message} - InnerException: {ex.InnerException?.Message}");
                throw;
            }
        }

        public void DeleteSchedulesByExpertId(int expertId)
        {
            Console.WriteLine($"Attempting to delete schedules for ExpertId: {expertId}");
            try
            {
                var schedules = _context.MedicalExpertSchedules
                    .Where(s => s.ExpertId == expertId)
                    .ToList();

                if (schedules.Any())
                {
                    _context.MedicalExpertSchedules.RemoveRange(schedules);
                    _context.SaveChanges();
                    Console.WriteLine($"Successfully deleted {schedules.Count} schedules for ExpertId: {expertId}");
                }
                else
                {
                    Console.WriteLine($"No schedules found for ExpertId: {expertId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting schedules for ExpertId {expertId}: {ex.Message} - InnerException: {ex.InnerException?.Message}");
                throw;
            }
        }
        public (List<MedicalExpert>, int totalItem) FindAllWithPagination(int pg, int pageSize)
        {
            var query = _context.MedicalExperts
                 .Include(me => me.Expert)
                 .Include(me => me.MedicalExpertSchedules)
                 .Include(me => me.Facility);

            int totalItem = query.Count();
            var data = query
                .Skip((pg - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (data, totalItem);
        }

        public (List<MedicalExpert>, int totalItem) SearchAndFilter(string searchTerm, string filterBy, string department, decimal? minPrice, decimal? maxPrice, int? minExperience, int? maxExperience, int pg, int pageSize)
        {
            var query = _context.MedicalExperts
                .Include(me => me.Expert)
                .Include(me => me.MedicalExpertSchedules)
                .Include(me => me.Facility)
                .AsQueryable();

            // Apply search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(me =>
                    (me.Expert != null && me.Expert.FullName.ToLower().Contains(searchTerm)) ||
                    me.Specialization.ToLower().Contains(searchTerm) ||
                    me.Department.ToLower().Contains(searchTerm) ||
                    (me.Facility != null && me.Facility.FacilityName.ToLower().Contains(searchTerm)) ||
                    (me.Facility != null && me.Facility.Address.ToLower().Contains(searchTerm))
                );
            }

            // Apply filters
            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(me => me.Department.ToLower().Contains(department.ToLower()));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(me => me.PriceBooking >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(me => me.PriceBooking <= maxPrice.Value);
            }

            if (minExperience.HasValue)
            {
                query = query.Where(me => me.ExperienceYears >= minExperience.Value);
            }

            if (maxExperience.HasValue)
            {
                query = query.Where(me => me.ExperienceYears <= maxExperience.Value);
            }

            // Apply sorting
            if (!string.IsNullOrEmpty(filterBy))
            {
                switch (filterBy.ToLower())
                {
                    case "name":
                        query = query.OrderBy(me => me.Expert.FullName);
                        break;
                    case "name_desc":
                        query = query.OrderByDescending(me => me.Expert.FullName);
                        break;
                    case "specialization":
                        query = query.OrderBy(me => me.Specialization);
                        break;
                    case "specialization_desc":
                        query = query.OrderByDescending(me => me.Specialization);
                        break;
                    case "experience":
                        query = query.OrderBy(me => me.ExperienceYears);
                        break;
                    case "experience_desc":
                        query = query.OrderByDescending(me => me.ExperienceYears);
                        break;
                    case "price":
                        query = query.OrderBy(me => me.PriceBooking);
                        break;
                    case "price_desc":
                        query = query.OrderByDescending(me => me.PriceBooking);
                        break;
                    default:
                        query = query.OrderBy(me => me.ExpertId);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(me => me.ExpertId);
            }

            int totalItem = query.Count();
            var data = query
                .Skip((pg - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (data, totalItem);
        }

        public List<MedicalExpert> SearchDoctors(string searchTerm)
        {
            searchTerm = searchTerm?.ToLower();

            var query = _context.MedicalExperts
                .Include(me => me.Expert)
                .Include(me => me.Facility)
                .Include(me => me.MedicalExpertSchedules)
                .Where(me =>
                    me.Expert != null && me.Expert.Status == true && me.MedicalExpertSchedules.Any() &&
                    (string.IsNullOrEmpty(searchTerm) ||
                    me.Expert.FullName.ToLower().Contains(searchTerm) ||
                 
                    me.Specialization.ToLower().Contains(searchTerm) ||
                    me.StartHour.ToString().Contains(searchTerm) ||
                    me.EndHour.ToString().Contains(searchTerm) ||
                    me.Department.ToLower().Contains(searchTerm)|| 
                    me.ExperienceYears.ToString().Contains(searchTerm) ||
                    me.Facility.FacilityName.ToLower().Contains(searchTerm) ||
                    me.Facility.Address.ToLower().Contains(searchTerm) ||
                    me.Facility.Address.ToLower().Contains(searchTerm) ||
                    me.Facility.Address.ToLower().Contains(searchTerm) ||
                    me.PriceBooking.ToString().Contains(searchTerm)));

            return query.ToList();
        }
        public async Task UpdateScheduleAsync(int expertId, List<string> selectedDays)
        {
            var existingSchedules = _context.MedicalExpertSchedules
                .Where(s => s.ExpertId == expertId)
                .ToList();
            _context.MedicalExpertSchedules.RemoveRange(existingSchedules);

            foreach (var day in selectedDays)
            {
                _context.MedicalExpertSchedules.Add(new MedicalExpertSchedule
                {
                    ExpertId = expertId,
                    DayOfWeek = day
                });
            }

            await _context.SaveChangesAsync();
        }
        public List<string> GetScheduleByExpertId(int expertId)
        {
            return _context.MedicalExpertSchedules
                .Where(s => s.ExpertId == expertId)
                .Select(s => s.DayOfWeek)
                .ToList();
        }

        public List<MedicalExpert> getExpertsByFacilityId(int facilityId)
        {
            return _context.MedicalExperts.Where(x => x.FacilityId == facilityId).Include(x => x.Expert).Include(x => x.MedicalExpertSchedules).ToList();
        }
        public List<RatingsAndFeedback> GetFeedbacksByExpertId(int expertId)
        {
            return _context.RatingsAndFeedbacks
                .Include(rf => rf.MedicalHistory)
                .ThenInclude(mh => mh.Appointment)
                .Where(rf => rf.MedicalHistory != null && rf.MedicalHistory.Appointment != null && rf.MedicalHistory.Appointment.ExpertId == expertId)
                .ToList();
        }
    }
}