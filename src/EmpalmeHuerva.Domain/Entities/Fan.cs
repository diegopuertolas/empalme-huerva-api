namespace EmpalmeHuerva.Domain.Entities;

public class Fan : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int MemberNumber { get; set; }
    public decimal MembershipFee { get; set; } = 20.00m;
    public DateTimeOffset JoinDate { get; set; }
}
