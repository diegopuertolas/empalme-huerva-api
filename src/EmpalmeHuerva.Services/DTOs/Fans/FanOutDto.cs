namespace EmpalmeHuerva.Services.DTOs.Fans;

public class FanOutDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int MemberNumber { get; set; }
    public decimal MembershipFee { get; set; }
    public DateTimeOffset JoinDate { get; set; }
}