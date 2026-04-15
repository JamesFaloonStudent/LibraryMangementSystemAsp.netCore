namespace jf_assigment_1.Models;

public record UserSummaryResponse(int UserId, string FirstName, string LastName, string Email, string? PhoneNumber, string UserName);

public record LoanSummaryResponse(int UserId, int EquipmentId, string EquipmentName, DateTime LoanDate, DateTime? CheckoutDate);