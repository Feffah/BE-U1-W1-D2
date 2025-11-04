namespace BE_U1_W1_D2
{
    public class Person
    {
        public string Name;
        public string Surname;
        public int Age;
    
    public Person(string name, string surname, int age)
        {
            this.Name = name;
            this.Surname = surname;
            this.Age = age;
        }

        // Metodi Get
        public string GetName() { return Name; }
        public string GetSurname() { return Surname; }
        public int GetAge() { return Age; }

        // Metodo Dettagli
        public string GetDetails()
        {
            return $"Name: {Name}, Surname: {Surname}, Age: {Age} years old.";
        }
    }
}
