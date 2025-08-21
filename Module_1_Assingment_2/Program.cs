namespace Module_1_Assingment_2
{

    // Task-1
    class Car
    {
        public string Brand { get; set; }  
        public string Model { get; set; }   
        public int Year { get; set; }       
        public int Mileage { get; set; }    
        public void Drive(int kilometers)
        {
            Mileage += kilometers;
            Console.WriteLine($"Car {Brand} {Model} has driven {kilometers} km. Total mileage: {Mileage} km.");
        }

        // Task-3
        public void ShowCarInfo()
        {
            Console.WriteLine(
                $"Car Info: Brand - {Brand}, Model - {Model}, Year - {Year}, Mileage - {Mileage}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Task-2
            Car car1 = new Car {Brand="Toyota", Model ="Corolla", Year = 2020, Mileage = 0 };
            Car car2 = new Car {Brand="Tesla", Model ="Model 3", Year = 2023, Mileage = 0 };

            car1.Drive(50);
            car2.Drive(120);
            car1.Drive(30);

            car1.ShowCarInfo();
            car2.ShowCarInfo();
        }
    }
}
