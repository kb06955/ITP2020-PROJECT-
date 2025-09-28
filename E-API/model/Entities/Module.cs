namespace E_API.model.Entities
{
    public class Module
    {
        public int Id { get; set; }
        public string ModuleName { get; set; }
        public int CourseId { get; set; }

        public Course Course { get; set; }
        public ICollection<TaskItem> Tasks { get; set; }
    }
}
