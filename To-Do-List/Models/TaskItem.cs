using System.ComponentModel.DataAnnotations;

namespace To_Do_List.Models
{
    public class TaskItem
    {
       
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Img { get; set; }
        public string ?Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }
       
    }
}
