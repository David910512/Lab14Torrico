namespace Lab14Torrico.DTO.Request
{
    //Estudiante dentro de una lista, el grado viene en el request padre
    public class StudentItemRequestV1
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
