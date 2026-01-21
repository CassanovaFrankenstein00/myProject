namespace myProject
{
    internal class Car
    {
        private string _Make;
        private string _Model;
        private string _Color;
        private int _Year;
        public Car()
        {
            _Make = string.Empty;
            _Model = string.Empty;
            _Color = string.Empty;
            _Year = 0;
        }
        public Car(string make, string model, string color, int year)
        {
            _Make = make;
            _Model = model;
            _Color = color;
            _Year = year;
        }
        public void setMake(string make)
        {
            _Make = make;
        }
        public string getMake()
        {
            return _Make;
        }
        public void setModel(string model)
        {
            _Model = model;
        }
        public string getModel()
        {
            return _Model;
        }
        public void setColor(string color)
        {
            _Color = color;
        }
        public string getColor()
        {
            return _Color;
        }
        public void setYear(int year)
        {
            _Year = year;
        }
        public int getYear()
        {
            return _Year;
        }
        static void Main(string[] args)
        {
            Car car1 = new Car("Toyota", "Camry", "Blue", 2020);

            Car car2 = new Car("Ford", "F-150", "Black", 2023);

            Car car3 = new Car();
            car3.setMake("Honda");
            car3.setModel("Civic");
            car3.setColor("Red");
            car3.setYear(2019);

            Car car4 = new Car();
            car4.setMake("Chevrolet");
            car4.setModel("Malibu");
            car4.setColor("White");
            car4.setYear(2021);

            displayCar(car1);
            displayCar(car2);
            displayCar(car3);
            displayCar(car4);
        }
        public static void displayCar(Car car)
        {
            System.Console.WriteLine($"Make: {car.getMake()}");
            System.Console.WriteLine($"Model: {car.getModel()}");
            System.Console.WriteLine($"Color: {car.getColor()}");
            System.Console.WriteLine($"Year: {car.getYear()}\n");
        }
    }
}
