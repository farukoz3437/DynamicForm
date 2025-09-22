namespace DynamicForm.Entities
{
    public class DynamicForm
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<FormField> Fields { get; set; }
    }
}
