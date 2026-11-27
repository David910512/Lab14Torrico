using Lab14Torrico.DTO.Request;
using Lab14Torrico.DTO.Response;
using Lab14Torrico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Torrico.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult<ResponseV1> Insert(StudentRequestV1 request)
        {
            //El grado debe existir y estar activo
            if (!_context.Grades.Any(x => x.GradeId == request.GradeId && x.isActive == true))
            {
                return BadRequest("El grado no existe");
            }

            //Convertir el request a model
            Student model = new Student
            {
                GradeId = request.GradeId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email
            };

            _context.Students.Add(model);
            _context.SaveChanges();

            return new ResponseV1 { Message = "Estudiante registrado", Affected = 1 };
        }

        //Solo modifica telefono y email
        [HttpPut]
        public ActionResult<ResponseV1> UpdateContact(StudentContactRequestV1 request)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == request.Id);

            if (student == null)
            {
                return NotFound("El estudiante no existe");
            }

            student.Phone = request.Phone;
            student.Email = request.Email;

            _context.SaveChanges();

            return new ResponseV1 { Message = "Datos de contacto actualizados", Affected = 1 };
        }

        //Solo modifica nombre y apellido
        [HttpPut]
        public ActionResult<ResponseV1> UpdatePersonal(StudentPersonalRequestV1 request)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == request.Id);

            if (student == null)
            {
                return NotFound("El estudiante no existe");
            }

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;

            _context.SaveChanges();

            return new ResponseV1 { Message = "Datos personales actualizados", Affected = 1 };
        }

        //Inserta varios estudiantes en un mismo grado con un solo SaveChanges
        [HttpPost]
        public ActionResult<ResponseV1> InsertListByGrade(StudentListByGradeRequestV1 request)
        {
            if (request.Students == null || request.Students.Count == 0)
            {
                return BadRequest("La lista de estudiantes esta vacia");
            }

            if (!_context.Grades.Any(x => x.GradeId == request.IdGrade && x.isActive == true))
            {
                return BadRequest("El grado no existe");
            }

            //Convertir cada item del request a model
            List<Student> models = request.Students
                .Select(x => new Student
                {
                    GradeId = request.IdGrade,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Phone = x.Phone,
                    Email = x.Email
                })
                .ToList();

            _context.Students.AddRange(models);
            _context.SaveChanges();

            return new ResponseV1 { Message = "Estudiantes registrados", Affected = models.Count };
        }
    }
}
