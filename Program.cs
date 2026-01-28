namespace vidame
{ 
    
    class Person
    {
        public int Id { get; set; }   

        public string nombre { get; set; }

        public int edad { get; set; }


        public Person( int ID, string nombre , int edad )

        {
            this.Id = Id;

            this.nombre = nombre;

            this.edad = edad;

        }

        public void Mostrar()
        { 
        
            Console.WriteLine($"ID: {Id}, Nombre: {nombre}, Edad : {edad}");
        
        
        }



    }








    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
