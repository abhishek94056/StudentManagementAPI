//import
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
//package
namespace StudentManagementAPI.Repositories
{                         //extends or implements (Colon:)
    public class StudentRepository : IStudentRepository
    {           //final   //Session
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)     //Constructor Injection
        {
            _context = context;  
        }

        public List<Student> GetAll()
        {                  //table  //executes SQL query
            return _context.Students.ToList();             //provide Entity Framework Core
        }

        public Student GetById(int id)
        {                 
            return _context.Students.Find(id);  //Returns null if not found
        }

        public void Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }

        public void Delete(Student student)
        {
            _context.Students.Remove(student);
            _context.SaveChanges();
        }
    }
}
