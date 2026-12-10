namespace EmployeeManagement.Helpers;

public static class ValidationPatterns
{
    // Indian pincode: 6 digits, cannot start with 0
    public const string Pincode = @"^[1-9][0-9]{5}$";
}
