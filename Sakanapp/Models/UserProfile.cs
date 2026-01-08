using System;
using System.Collections.Generic;

namespace Sakanapp.Models;

public partial class UserProfile
{
    public int ProfileId { get; set; }

    public int? UserId { get; set; }

    public string? Gender { get; set; }

    public string? UniversityJob { get; set; }

    public string? SmokingHabit { get; set; }

    public string? SleepSchedule { get; set; }

    public string? CleanlinessLevel { get; set; }

    public bool? PetFriendly { get; set; }

    public string? Bio { get; set; }

    public virtual User? User { get; set; }
}
