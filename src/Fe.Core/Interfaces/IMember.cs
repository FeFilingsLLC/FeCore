namespace Fe.Core.Interfaces
{
    public interface IMember
    {
        #region Properties
        string MemberID { get; }
        string Name { get; }
        string Email { get; }
        string PasswordHash { get; }
        #endregion
    }
}
