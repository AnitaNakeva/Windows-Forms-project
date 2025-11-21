namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// Абстрактен базов клас за хора в системата
    /// Демонстрира абстракция и наследяване
    /// </summary>
    public abstract class Person : IHasId
    {
        public string Id { get; protected set; }

        public string FullName { get; protected set; }

        protected Person(string id, string fullName)
        {
            SetId(id);
            SetFullName(fullName);
        }

        protected void SetId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new DomainValidationException("Идентификаторът не може да е празен.");
            Id = id.Trim();
        }

        protected void SetFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainValidationException("Трите имена са задължителни.");
            FullName = fullName.Trim();
        }

        public override string ToString() => $"{FullName} ({Id})";
    }
}
