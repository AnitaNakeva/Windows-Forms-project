namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// Интерфейс за обекти с уникален идентификатор
    /// </summary>
    public interface IHasId
    {
        string Id { get; }
    }
}
