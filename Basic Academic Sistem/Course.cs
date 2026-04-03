class Course
{
    private string? _courseName;
    private int _maxCapacity;
    int courses;
    List<string> AllCourses = new List<string>();
    private List<int> StudentsInCourse = new List<int>();

    public Course(string? courseName, int maxCapacity)
    {
        CourseName = courseName;
        MaxCapacity = maxCapacity;
        courses++;
        AllCourses.Add(courseName);
    }
    public static bool Enrollment(Course course, Student student, int searchCarnet)
    {
        if (course == null || student == null)
            return false;

        bool exists = student.existingCarnets != null && student.existingCarnets.Contains(searchCarnet);
        if (!exists)
        {
            Console.WriteLine("El carnet no existe en la lista de carnets existentes.");
            return false;
        }

        if (course.StudentsInCourse.Contains(searchCarnet))
        {
            Console.WriteLine("El estudiante ya está inscrito en el curso.");
            return false;
        }

        if (course.StudentsInCourse.Count >= course.MaxCapacity)
        {
            Console.WriteLine("El curso ha alcanzado su capacidad máxima.");
            return false;
        }

        course.StudentsInCourse.Add(searchCarnet);
        Console.WriteLine("El estudiante ha sido inscrito en el curso.");
        return true;
    }

    public void ShowCourses()
    {
        Console.WriteLine("Cursos disponibles:");
        foreach (string course in AllCourses)
        {
            Console.WriteLine(course);
        }
    }

    public void ShowEnrolledStudents()
    {
        Console.WriteLine("Estudiantes inscritos en el curso:");
        foreach (int carnet in StudentsInCourse)
        {
            Console.WriteLine(carnet);
        }
    }

    public string? CourseName
    {
        get { return _courseName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del curso no puede quedar en blanco");
            }
            _courseName = (value.Trim()).ToUpper();
        }
    }

    public int MaxCapacity 
    {
        get { return _maxCapacity; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("La capacidad máxima debe ser mayor que cero");
            }
            _maxCapacity = value;
        }
    }
}