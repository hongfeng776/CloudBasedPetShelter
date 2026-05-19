using System;

namespace CloudBasedPetShelter.Models
{
    public enum AdoptionStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    }

    [Serializable]
    public class AdoptionRecord
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string AdopterName { get; set; }
        public string AdopterPhone { get; set; }
        public string AdopterEmail { get; set; }
        public string AdopterAddress { get; set; }
        public string AdopterIdCard { get; set; }
        public bool HasExperience { get; set; }
        public bool HasOtherPets { get; set; }
        public string LivingSituation { get; set; }
        public string ReasonForAdoption { get; set; }
        public AdoptionStatus Status { get; set; }
        public DateTime ApplicationDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApprovedBy { get; set; }
        public string Notes { get; set; }
        public float AdoptionFeePaid { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }

        public AdoptionRecord()
        {
            CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            UpdatedAt = CreatedAt;
            Status = AdoptionStatus.Pending;
            ApplicationDate = DateTime.Now;
        }

        public string GetStatusName()
        {
            return Status switch
            {
                AdoptionStatus.Pending => "待审核",
                AdoptionStatus.Approved => "已通过",
                AdoptionStatus.Rejected => "已拒绝",
                AdoptionStatus.Cancelled => "已取消",
                _ => "未知"
            };
        }
    }
}
