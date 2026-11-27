namespace Lab14Torrico.DTO.Request
{
    public class EnrollmentRequestV1
    {
        public int IdStudent { get; set; }
        public List<EnrollmentCourseRequestV1> Courses { get; set; }
    }
}
