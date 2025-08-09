using System.ComponentModel.DataAnnotations;

namespace AzureVault.Model
{
    public class MasterApiKey
    {
        [Key]
        public int ConfigId { get; set; }
        public string ProjectName { get; set; }
        public string KeyName { get; set; }
        public string KeyValue { get; set; }
        public DateTime LastRotated { get; set; }
        public int RotationMinutes { get; set; }
        public DateTime NextRotation { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
