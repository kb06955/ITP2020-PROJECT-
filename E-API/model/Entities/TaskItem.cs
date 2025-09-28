namespace E_API.model.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string TaskId { get; set; }   // auto-generated
        public string TaskName { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Not Started";

        public int ModuleId { get; set; }
        public Module Module { get; set; }
    }
}
