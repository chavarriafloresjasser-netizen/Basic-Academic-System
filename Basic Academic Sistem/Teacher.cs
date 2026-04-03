class Teacher : Person
{
    private string? _specialty;
    public Teacher(string? name, int identificationNumber, string? specialty) : base(name, identificationNumber)
    {
        Specialty = specialty;
    }

    public override void DisplayInformation()
    {
        Console.WriteLine("=======Profesor=======");
        Console.WriteLine($"Nombre: {Name}");
        Console.WriteLine($"Identificación: {Identification}");
        Console.WriteLine($"Especialidad: {Specialty}");
        Console.WriteLine("======================");
    }

    public string Specialty
    {
        get { return _specialty; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La especialidad no puede quedar en blanco");
            }
            _specialty = (value.Trim()).ToUpper();
        }
    }
}