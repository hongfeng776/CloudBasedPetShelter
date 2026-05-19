using System;

namespace CloudBasedPetShelter.Models
{
    public enum PetType
    {
        Dog,
        Cat,
        Bird,
        Rabbit,
        Hamster,
        Other
    }

    public enum PetStatus
    {
        Available,
        Adopted,
        Pending,
        InTreatment
    }

    [Serializable]
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public PetType Type { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public float Weight { get; set; }
        public string Gender { get; set; }
        public string Color { get; set; }
        public string Description { get; set; }
        public PetStatus Status { get; set; }
        public string ImageUrl { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime? AdoptionDate { get; set; }
        public bool Vaccinated { get; set; }
        public bool Neutered { get; set; }
        public string SpecialNeeds { get; set; }
        public float AdoptionFee { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }

        public Pet()
        {
            CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            UpdatedAt = CreatedAt;
            Status = PetStatus.Available;
        }

        public string GetPetTypeName()
        {
            return Type switch
            {
                PetType.Dog => "狗",
                PetType.Cat => "猫",
                PetType.Bird => "鸟",
                PetType.Rabbit => "兔子",
                PetType.Hamster => "仓鼠",
                PetType.Other => "其他",
                _ => "未知"
            };
        }

        public string GetStatusName()
        {
            return Status switch
            {
                PetStatus.Available => "可领养",
                PetStatus.Adopted => "已领养",
                PetStatus.Pending => "待审核",
                PetStatus.InTreatment => "治疗中",
                _ => "未知"
            };
        }
    }
}
