namespace EngineeringLibrary.Common.Base;

public interface IVersionedEntity
{
    byte[] RowVersion { get; }

    void SetRowVersion(byte[] rowVersion);
}
