using Lab14Torrico.DTO.Request;
using Lab14Torrico.DTO.Response;
using Lab14Torrico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Torrico.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Matricula a un estudiante en una lista de cursos
        [HttpPost]
        public ActionResult<ResponseV1> Enroll(EnrollmentRequestV1 request)
        {
            if (request.Courses == null || request.Courses.Count == 0)
            {
                return BadRequest("La lista de cursos esta vacia");
            }

            if (!_context.Students.Any(x => x.StudentId == request.IdStudent))
            {
                return BadRequest("El estudiante no existe");
            }

            List<int> ids = request.Courses.Select(x => x.CourseId).Distinct().ToList();

            //Todos los cursos deben existir y estar activos
            List<int> activeIds = _context.Courses
                .Where(x => ids.Contains(x.CourseId) && x.isActive == true)
                .Select(x => x.CourseId)
                .ToList();

            if (activeIds.Count != ids.Count)
            {
                List<int> notFound = ids.Except(activeIds).ToList();
                return BadRequest("Cursos no encontrados: " + string.Join(", ", notFound));
            }

            //No se vuelve a matricular en un curso donde ya esta matriculado
            List<int> enrolledIds = _context.Enrollments
                .Where(x => x.StudentId == request.IdStudent && ids.Contains(x.CourseId))
                .Select(x => x.CourseId)
                .ToList();

            DateTime now = DateTime.Now;

            List<Enrollment> models = ids
                .Except(enrolledIds)
                .Select(courseId => new Enrollment
                {
                    StudentId = request.IdStudent,
                    CourseId = courseId,
                    Date = now
                })
                .ToList();

            _context.Enrollments.AddRange(models);
            _context.SaveChanges();

            return new ResponseV1 { Message = "Matricula registrada", Affected = models.Count };
        }
    }
}
