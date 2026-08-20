using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Models
{
    public class AIModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public DateTime DeployedDate { get; set; }

        public string Type { get; set; } = null!;

        public decimal Accuracy { get; set; }

        public decimal Precision { get; set; }

        public decimal Recall { get; set; }

        public decimal F1Score { get; set; }

        public AIModelTrainingDetails TrainingDetails { get; set; } = null!;
    }
    public class AIModelTrainingDetails
    {
        public int Id { get; set; }

        public string DatasetName { get; set; } = null!;

        public int TotalImages { get; set; }

        public int Epochs { get; set; }

        public int BatchSize { get; set; }

        public decimal LearningRate { get; set; }

        public string Optimizer { get; set; } = null!;

        public string TrainingTime { get; set; } = null!;

        public string GPUUsed { get; set; } = null!;

        public int AIModelId { get; set; }

        public AIModel AIModel { get; set; } = null!;
    }

}
