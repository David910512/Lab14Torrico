using Lab14Torrico.DTO.Request;
using Lab14Torrico.DTO.Response;
using Lab14Torrico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Torrico.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult<ResponseV1> Insert(CourseRequestV1 request)
        {
            //Convertir el request a model
            Course model = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                isActive = true
            };

            _context.Courses.Add(model);
            _context.SaveChanges();

            return new ResponseV1 { Message = "Curso registrado", Affected = 1 };
        }

        //Eliminacion logica: solo se desactiva el registro
        [HttpDelete]
        public ActionResult<ResponseV1> Delete(CourseDeleteRequestV1 request)
        {
            var course = _context.Courses.FirstOrDefault(x => x.CourseId == request.Id && x.isActive == true);

            if (course == null)
            {
                return NotFound("El curso no existe");
            }

            course.isActive = false;
            _context.SaveChanges();

            return new ResponseV1 { Message = "Curso eliminado", Affected = 1 };
        }

        //Eliminacion logica de varios cursos, se guarda todo en un solo SaveChanges
        [HttpDelete]
        public ActionResult<ResponseV1> DeleteList(CourseDeleteListRequestV1 request)
        {
            if (request.Courses == null || request.Courses.Count == 0)
            {
                return BadRequest("La lista de cursos esta vacia");
            }

            List<int> ids = request.Courses.Select(x => x.Id).Distinct().ToList();

            List<Course> courses = _context.Courses
                .Where(x => ids.Contains(x.CourseId) && x.isActive == true)
                .ToList();

            //Si algun curso no existe no se elimina ninguno
            if (courses.Count != ids.Count)
            {
                List<int> notFound = ids.Except(courses.Select(x => x.CourseId)).ToList();
                return NotFound("Cursos no encontrados: " + string.Join(", ", notFound));
            }

            foreach (Course course in courses)
            {
                course.isActive = false;
            }

            _context.SaveChanges();

            return new ResponseV1 { Message = "Cursos eliminados", Affected = courses.Count };
        }
    }
}
