namespace StudentRegistryApp.Domain
{
    /// <summary>
    /// Демонстрира наследяване, eнкапсулация и ToString полиморфизъм
    /// </summary>
    public class Student : Person
    {
        public int Year { get; private set; }

        private Student(string facultyNumber, string fullName, int year)
            : base(facultyNumber, fullName)
        {
            SetYear(year);
        }

        public static Student Create(string facultyNumber, string fullName, int year)
            => new Student(facultyNumber, fullName, year);

        public void Update(string fullName, int year)
        {
            SetFullName(fullName);
            SetYear(year);
        }

        private void SetYear(int year)
        {
            if (year < 1 || year > 4)
                throw new DomainValidationException("Курсът трябва да е между 1 и 4.");
            Year = year;
        }

        public string FacultyNumber => Id;

        public override string ToString() => $"{FullName} – Ф№ {FacultyNumber}, Курс {Year}";
    }
}
