namespace Lab14Torrico.DTO.Request
{
    public class StudentListByGradeRequestV1
    {
        public int IdGrade { get; set; }
        public List<StudentItemRequestV1> Students { get; set; }
    }
}
