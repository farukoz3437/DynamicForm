namespace DynamicForm.Entities
{
    public class FormSubmission
    {
        public int Id { get; set; }
        public int DynamicFormId { get; set; }
        // Dinamik alan isimlerine karşılık gelen değerleri JSON olarak saklayabilirsiniz
        public string SubmissionData { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
