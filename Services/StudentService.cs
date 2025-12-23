using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public List<Student> GetAllStudents()
        {
            return _repository.GetAll();
        }

        public Student GetStudentById(int id)
        {
            return _repository.GetById(id);
        }

        public void AddStudent(Student student)
        {
            _repository.Add(student);
        }

        public void UpdateStudent(int id, Student student)
        {
            var existing = _repository.GetById(id);
            if (existing == null) return;

            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Course = student.Course;

            _repository.Update(existing);
        }

        public void DeleteStudent(int id)
        {
            var student = _repository.GetById(id);
            if (student == null) return;

            _repository.Delete(student);
        }
    }
}
