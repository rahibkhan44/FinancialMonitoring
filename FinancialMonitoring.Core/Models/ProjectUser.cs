using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialMonitoring.Core.Models
{
    public class ProjectUser
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public int AssignedByUserId { get; set; }

        // Navigation properties
        public Project Project { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
