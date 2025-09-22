using DynamicForm.Entities;

namespace DynamicForm.Models
{
    public class DynamicFormModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<FormFieldModel> Fields { get; set; }
    }
}
