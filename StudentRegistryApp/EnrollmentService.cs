using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// Сървиз за записване на студенти в курсове
    /// Показва събитие StudentEnrolled и LINQ операции
    /// </summary>
    public class EnrollmentService
    {
        private readonly IRepository<Student> _students;
        private readonly IRepository<Course> _courses;

        // Делегат и събитие – при успешно записване.
        public event EventHandler<string> StudentEnrolled;

        // in-memory релация StudentId -> множество CourseIds
        private readonly Dictionary<string, HashSet<string>> _enrollments =
            new Dictionary<string, HashSet<string>>();

        public EnrollmentService(IRepository<Student> students, IRepository<Course> courses)
        {
            _students = students;
            _courses = courses;
        }

        public IEnumerable<Student> SearchStudents(string query)
        {
            query = (query ?? string.Empty).Trim().ToLowerInvariant();
            return _students.GetAll()
                .Where(s => s.FullName.ToLowerInvariant().Contains(query)
                         || s.FacultyNumber.ToLowerInvariant().Contains(query))
                .OrderBy(s => s.FullName);
        }

        public IReadOnlyCollection<Course> GetAllCourses()
        {
            return _courses.GetAll().ToList();
        }

        public void Enroll(string facultyNumber, string courseId)
        {
            var student = _students.GetById(facultyNumber);
            if (student == null) throw new DomainValidationException("Студентът не е намерен.");

            var course = _courses.GetById(courseId);
            if (course == null) throw new DomainValidationException("Курсът не е намерен.");

            HashSet<string> set;
            if (!_enrollments.TryGetValue(student.FacultyNumber, out set))
            {
                set = new HashSet<string>();
                _enrollments[student.FacultyNumber] = set;
            }

            if (!set.Add(course.Id))
                throw new DomainValidationException("Студентът вече е записан в този курс.");

            if (StudentEnrolled != null)
                StudentEnrolled(this, student.FullName + " е записан в " + course.Title);
        }

        public void Unenroll(string facultyNumber, string courseId)
        {
            HashSet<string> set;
            if (_enrollments.TryGetValue(facultyNumber, out set))
            {
                if (!set.Remove(courseId))
                    throw new DomainValidationException("Студентът не е записан в този курс.");
            }
            else
            {
                throw new DomainValidationException("Студентът няма записвания.");
            }
        }

        public IEnumerable<Course> GetCoursesFor(string facultyNumber)
        {
            HashSet<string> set;
            if (_enrollments.TryGetValue(facultyNumber, out set))
            {
                return set.Select(id => _courses.GetById(id))
                          .Where(c => c != null)
                          .Cast<Course>()
                          .ToList();
            }
            return Enumerable.Empty<Course>();
        }
    }
}
