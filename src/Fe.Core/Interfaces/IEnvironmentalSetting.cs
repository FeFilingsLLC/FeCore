namespace Fe.Core.Interfaces
{
    public interface IEnvironmentalSetting
    {
        #region Properties
        string SettingID { get; }
        string Platform { get; }
        object Value { get; }
        #endregion
    }
}
