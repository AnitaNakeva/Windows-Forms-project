namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// Курс, в който студент може да се запише
    /// </summary>
    public class Course : IHasId
    {
        public string Id { get; }
        public string Title { get; }

        public Course(string id, string title)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new DomainValidationException("Course Id е задължителен.");
            if (string.IsNullOrWhiteSpace(title)) throw new DomainValidationException("Course Title е задължителен.");
            Id = id.Trim();
            Title = title.Trim();
        }

        public override string ToString() => $"{Title} ({Id})";
    }
}
