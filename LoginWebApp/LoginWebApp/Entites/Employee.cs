namespace LoginWebApp.Entites
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastModificationDate { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Postion { get; set; }
        public string? Department { get; set; }
        public string? EmailAddress { get; set; }
    }
}
