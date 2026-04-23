namespace RestApi
{
    public class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int Age { get; set; }
        public required string Class { get; set; }
        public string? Email { get; set; }
        public required string Phone { get; set; }


    }
}
