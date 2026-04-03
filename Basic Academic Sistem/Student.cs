class Student : Person
{
    private int _carnet;
    public List<int> existingCarnets = new List<int>();

    public Student(string? name, int identificationNumber, int carnet) : base(name, identificationNumber)
    {
        Carnet = carnet;
        existingCarnets.Add(carnet);
    }

    public override void DisplayInformation()
    {
        Console.WriteLine("=======Estudiante=======");
        Console.WriteLine($"Nombre: {Name}");
        Console.WriteLine($"Identificación: {Identification}");
        Console.WriteLine($"Carnet: {Carnet}");
        Console.WriteLine("========================");
    }

    public int Carnet
    {
        get { return _carnet; }
        set
        {
            if (value <= 999999)
            {
                throw new ArgumentException("Cantidad de caracteres no validos");
            }
            else if (value > 9999999)
            {
                throw new ArgumentException("Cantidad de caracteres no validos");
            }
            
            if (existingCarnets.Contains(value))
            {
                throw new ArgumentException("El número de carnet ya existe");
            }
            _carnet = value;
        }
    }
}