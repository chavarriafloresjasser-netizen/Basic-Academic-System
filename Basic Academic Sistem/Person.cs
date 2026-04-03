abstract class Person
{
    protected string? _name;
    protected int _identificationNumber;
    List<int> existingIds = new List<int>();

    public Person(string? name, int identificationNumber)
    {
        Name = name;
        Identification = identificationNumber;
        existingIds.Add(identificationNumber);
    }

    public abstract void DisplayInformation();

    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre no puede quedar en blanco");
            }

            _name = (value.Trim()).ToUpper();
        }
    }

    public int Identification
    {
        get { return _identificationNumber; }
        set
        {
            if (value <= 99999)
            {
                throw new ArgumentException("Cantidad de caracteres no validos");
            }
            else if (value > 999999)
            {
                throw new ArgumentException("Cantidad de caracteres no validos");
            }
            
            if (existingIds.Contains(value))
            {
                throw new ArgumentException("El número de identificación ya existe");
            }
           
            _identificationNumber = value;
        }
    }
}