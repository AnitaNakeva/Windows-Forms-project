using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using StudentRegistryApp.Domain;


namespace StudentRegistryApp
{
    /// <summary>
    /// Главна форма на приложението
    /// </summary>
    public partial class MainForm : Form
    {
        private const string StudentFullName = "Анита Димитрова Накева";
        private const string StudentFacultyNumber = "F113412";
        
        private readonly IRepository<Student> _studentRepo = new InMemoryRepository<Student>();
        private readonly IRepository<Course> _courseRepo = new InMemoryRepository<Course>();
        private readonly EnrollmentService _service;

        private TextBox txtFullName, txtFaculty, txtYear, txtSearch;
        private ComboBox cmbCourses;
        private ListBox lstStudents, lstCourses, lstLog;
        private Button btnAdd, btnUpdate, btnDelete, btnEnroll, btnUnenroll, btnExport;

        public MainForm()
        {
            _service = new EnrollmentService(_studentRepo, _courseRepo);
            _service.StudentEnrolled += delegate (object s, string msg)
            {
                lstLog.Items.Add(DateTime.Now.ToShortTimeString() + "  " + msg);
            };

            SeedCourses();
            BuildUi();
            RefreshStudents();
        }


        /// <summary>Инициализира курсове</summary>
        private void SeedCourses()
        {
            _courseRepo.Add(new Course("DM", "Дискретна математика"));
            _courseRepo.Add(new Course("LA", "Линейна алгебра"));
            _courseRepo.Add(new Course("PJ", "Приложно програмиране с Java"));
            _courseRepo.Add(new Course("DB", "Бази от данни"));
        }

        /// <summary>Създава контролите</summary>
        private void BuildUi()
        {
            Text = "Student Registry – " + StudentFullName + ", FN " + StudentFacultyNumber;
            Width = 1000; Height = 650; StartPosition = FormStartPosition.CenterScreen;

            // Полета за студент
            Label lblName = new Label { Left = 20, Top = 20, Width = 120, Text = "Три имена:" };
            txtFullName = new TextBox { Left = 150, Top = 18, Width = 250 };

            Label lblFac = new Label { Left = 20, Top = 50, Width = 120, Text = "Фак. номер:" };
            txtFaculty = new TextBox { Left = 150, Top = 48, Width = 250 };

            Label lblYear = new Label { Left = 20, Top = 80, Width = 120, Text = "Курс (1-4):" };
            txtYear = new TextBox { Left = 150, Top = 78, Width = 100 };

            btnAdd = new Button { Left = 420, Top = 18, Width = 120, Text = "Добави" };
            btnUpdate = new Button { Left = 420, Top = 48, Width = 120, Text = "Редактирай" };
            btnDelete = new Button { Left = 420, Top = 78, Width = 120, Text = "Изтрий" };
            btnAdd.Click += delegate { TryUiAction(AddStudent); };
            btnUpdate.Click += delegate { TryUiAction(UpdateStudent); };
            btnDelete.Click += delegate { TryUiAction(DeleteStudent); };

            // Списък със студенти
            lstStudents = new ListBox { Left = 20, Top = 120, Width = 520, Height = 380 };
            lstStudents.SelectedIndexChanged += delegate { RefreshCoursesForSelected(); };

            // Курсове + записване/отписване
            cmbCourses = new ComboBox { Left = 560, Top = 18, Width = 400, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCourses.Items.AddRange(_courseRepo.GetAll().Cast<object>().ToArray());

            btnEnroll = new Button { Left = 560, Top = 48, Width = 190, Text = "Запиши в курс" };
            btnUnenroll = new Button { Left = 770, Top = 48, Width = 190, Text = "Отпиши от курс" };
            btnEnroll.Click += delegate { TryUiAction(EnrollSelected); };
            btnUnenroll.Click += delegate { TryUiAction(UnenrollSelected); };

            lstCourses = new ListBox { Left = 560, Top = 80, Width = 400, Height = 200 };

            // Търсене + Експорт
            Label lblSearch = new Label { Left = 20, Top = 520, Width = 120, Text = "Търси:" };
            txtSearch = new TextBox { Left = 150, Top = 518, Width = 250 };
            txtSearch.TextChanged += delegate { RefreshStudents(); };

            btnExport = new Button { Left = 420, Top = 516, Width = 120, Text = "Експорт CSV" };
            btnExport.Click += delegate { TryUiAction(ExportCsv); };

            // Лог на събитията
            Label lblLog = new Label { Left = 560, Top = 300, Width = 200, Text = "Лог на събитията:" };
            lstLog = new ListBox { Left = 560, Top = 320, Width = 400, Height = 180 };

            Controls.AddRange(new Control[]
            {
                lblName, txtFullName, lblFac, txtFaculty, lblYear, txtYear,
                btnAdd, btnUpdate, btnDelete, lstStudents,
                cmbCourses, btnEnroll, btnUnenroll, lstCourses,
                lblSearch, txtSearch, btnExport, lblLog, lstLog
            });
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        /// <summary>Обща обвивка за екшъни от UI – хваща и показва грешки</summary>
        private void TryUiAction(Action action)
        {
            try { action(); }
            catch (DomainValidationException ex)
            {
                MessageBox.Show(ex.Message, "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddStudent()
        {
            Student s = Student.Create(txtFaculty.Text, txtFullName.Text, ParseYear(txtYear.Text));
            _studentRepo.Add(s);
            RefreshStudents(true);
        }

        private void UpdateStudent()
        {
            Student s = _studentRepo.GetById(txtFaculty.Text);
            if (s == null) throw new DomainValidationException("Студентът липсва.");
            s.Update(txtFullName.Text, ParseYear(txtYear.Text));
            _studentRepo.Update(s);
            RefreshStudents(false);
        }

        private void DeleteStudent()
        {
            Student s = lstStudents.SelectedItem as Student;
            if (s != null)
            {
                _studentRepo.Remove(s.FacultyNumber);
                RefreshStudents(true);
            }
            else throw new DomainValidationException("Избери студент.");
        }

        private void EnrollSelected()
        {
            Student s = lstStudents.SelectedItem as Student;
            if (s == null) throw new DomainValidationException("Избери студент.");
            Course c = cmbCourses.SelectedItem as Course;
            if (c == null) throw new DomainValidationException("Избери курс.");
            _service.Enroll(s.FacultyNumber, c.Id);
            RefreshCoursesForSelected();
        }

        private void UnenrollSelected()
        {
            Student s = lstStudents.SelectedItem as Student;
            if (s == null) throw new DomainValidationException("Избери студент.");
            Course c = lstCourses.SelectedItem as Course;
            if (c == null) throw new DomainValidationException("Избери курс от списъка на студента.");
            _service.Unenroll(s.FacultyNumber, c.Id);
            RefreshCoursesForSelected();
        }

        private void ExportCsv()
        {
            var sep = CultureInfo.CurrentCulture.TextInfo.ListSeparator;

            // Взимаме всички студенти (според търсенето)
            var students = _service.SearchStudents(txtSearch.Text).ToList();

            var lines = new List<string>();

            lines.Add(string.Join(sep, "FacultyNumber", "FullName", "Year", "Courses"));

            foreach (var s in students)
            {
                // Взимаме курсовете за този студент от EnrollmentService
                var courses = _service.GetCoursesFor(s.FacultyNumber);

                string coursesJoined = string.Join(" | ", courses.Select(c => c.Title));

                // Добавяме реда в CSV-то
                lines.Add(string.Join(sep,
                    s.FacultyNumber,
                    s.FullName,
                    s.Year.ToString(),
                    coursesJoined));
            }

            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "students_export.csv");

            File.WriteAllLines(path, lines, Encoding.UTF8);

            MessageBox.Show("Експортът е готов:\n" + path, "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void RefreshStudents()
        {
            RefreshStudents(false);
        }

        private void RefreshStudents(bool clearInputs)
        {
            var items = _service.SearchStudents(txtSearch.Text).ToArray();
            lstStudents.Items.Clear();
            lstStudents.Items.AddRange(items);

            if (clearInputs)
            {
                txtFullName.Clear();
                txtFaculty.Clear();
                txtYear.Clear();
                lstCourses.Items.Clear();
            }
        }

        private void RefreshCoursesForSelected()
        {
            Student s = lstStudents.SelectedItem as Student;
            if (s != null)
            {
                txtFullName.Text = s.FullName;
                txtFaculty.Text = s.FacultyNumber;
                txtYear.Text = s.Year.ToString();

                var enrolled = _service.GetCoursesFor(s.FacultyNumber).ToArray();
                lstCourses.Items.Clear();
                lstCourses.Items.AddRange(enrolled);
            }
        }

        private static int ParseYear(string text)
        {
            int y;
            if (!int.TryParse(text, out y))
                throw new DomainValidationException("Курсът трябва да е цяло число 1..4.");
            return y;
        }
    }
}
