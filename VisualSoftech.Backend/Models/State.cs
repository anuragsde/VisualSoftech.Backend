using System.Text.Json.Serialization;

namespace VisualSoftech.Backend.Models
{
    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property (ek state ke multiple students)

        [JsonIgnore]
        public ICollection<StudentMaster>? Students { get; set; }
    }
}
