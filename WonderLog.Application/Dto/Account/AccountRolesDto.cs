namespace WonderLog.Application.Dto
{
    public class AccountRolesDto
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? RoleId { get; set; }

        public override string ToString() => Name!;
    }
}
