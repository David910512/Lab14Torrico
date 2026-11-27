using Lab14Torrico.DTO.Request;
using Lab14Torrico.DTO.Response;
using Lab14Torrico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Torrico.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GradesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult<ResponseV1> Insert(GradeRequestV1 request)
        {
            //Convertir el request a model
            Grade model = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                isActive = true
            };

            _context.Grades.Add(model);
            _context.SaveChanges();

            return new ResponseV1 { Message = "Grado registrado", Affected = 1 };
        }

        //Eliminacion logica: solo se desactiva el registro
        [HttpDelete]
        public ActionResult<ResponseV1> Delete(GradeDeleteRequestV1 request)
        {
            var grade = _context.Grades.FirstOrDefault(x => x.GradeId == request.Id && x.isActive == true);

            if (grade == null)
            {
                return NotFound("El grado no existe");
            }

            grade.isActive = false;
            _context.SaveChanges();

            return new ResponseV1 { Message = "Grado eliminado", Affected = 1 };
        }
    }
}
