using System.Text.Json.Serialization;

namespace DIYPlatform.WebAPI.Dtos
{
    public class ModelDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public  string  Area { get; set; }
        public List<string> Tags { get; set; }
        public List<string> Comments { get; set; } 
        public string? CreatedBy { get; set; }
        public bool IsApproved { get; set; } 


    }
}
