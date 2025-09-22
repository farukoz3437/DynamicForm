using DynamicForm.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DynamicForm.Entities
{
    public class FormField
    {
        public int Id { get; set; }
        public int DynamicFormId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public FieldType FieldType { get; set; } // "text", "select", "radio", "checkbox", "date"
        public string FieldName { get; set; } // Örneğin: "firstName"
        public string? Label { get; set; }     // Görüntülenecek açıklama metni
                                              // Seçenek gerektiren alanlar için; örn. select, radio, checkbox
        public string? Options { get; set; }   // Virgülle ayrılmış seçenekler veya JSON formatında
        public string? EditorContent { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsRequired { get; set; } = false;
    }
}
