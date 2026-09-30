using QuickPark.API.Enums;

namespace QuickPark.API.Models;


public class ParkingStaff
{
    public Guid Id { get; set; }
        = Guid.NewGuid();



    // Login account
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;



    // Owner account
    public Guid ProviderId { get; set; }

    public ParkingProvider Provider { get; set; } = null!;



    // Assigned branch
    public Guid FacilityId { get; set; }

    public ParkingFacility Facility { get; set; } = null!;



    // Staff category
    public StaffType Type { get; set; }



    // Job title
    public string Position { get; set; }
        = string.Empty;



    // Permission controls

    public bool CanManageReservations { get; set; }

    public bool CanCheckInVehicle { get; set; }

    public bool CanCheckOutVehicle { get; set; }

    public bool CanViewReports { get; set; }

    public bool CanManageStaff { get; set; }



    public bool IsActive { get; set; }
        = true;



    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;


    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;
}