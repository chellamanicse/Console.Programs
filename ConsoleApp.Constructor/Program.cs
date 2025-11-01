using System;

namespace ConstructorDemo
{
    // 🧱 1️⃣ Default + Parameterized + Copy + Overloaded Constructors
    class Car
    {
        public string Brand;
        public string Model;
        public int Year;

        // ✅ Default Constructor
        public Car()
        {
            Brand = "Unknown";
            Model = "N/A";
            Year = 0;
            Console.WriteLine("Default Constructor called");
        }

        // ✅ Parameterized Constructor
        public Car(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Console.WriteLine("Parameterized Constructor called");
        }

        // ✅ Copy Constructor
        public Car(Car car)
        {
            Brand = car.Brand;
            Model = car.Model;
            Year = car.Year;
            Console.WriteLine("Copy Constructor called");
        }

        public void Display()
        {
            Console.WriteLine($"Brand: {Brand}, Model: {Model}, Year: {Year}");
        }
    }

    // ⚙️ 2️⃣ Static Constructor Example
    class Config
    {
        public static string AppName;
        public static string Version;

        // ✅ Static Constructor (runs only once)
        static Config()
        {
            AppName = "Car Management System";
            Version = "v1.0";
            Console.WriteLine("Static Constructor called");
        }

        public static void DisplayInfo()
        {
            Console.WriteLine($"App: {AppName}, Version: {Version}");
        }
    }

    // 🧩 3️⃣ Private Constructor (Singleton Example)
    class Logger
    {
        private static Logger _instance;

        // ✅ Private Constructor
        private Logger()
        {
            Console.WriteLine("Private Constructor called (Singleton instance created)");
        }

        // Static method to return single instance
        public static Logger GetInstance()
        {
            if (_instance == null)
                _instance = new Logger();

            return _instance;
        }

        public void Log(string message)
        {
            Console.WriteLine($"[Log]: {message}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Constructor Demo ===\n");

            // 🔹 Static Constructor demo
            Config.DisplayInfo(); // static constructor triggers automatically

            Console.WriteLine("\n--- Car Constructors ---");

            // 🔹 Default Constructor
            Car car1 = new Car();
            car1.Display();

            // 🔹 Parameterized Constructor
            Car car2 = new Car("BMW", "X5", 2024);
            car2.Display();

            // 🔹 Copy Constructor
            Car car3 = new Car(car2);
            car3.Display();

            Console.WriteLine("\n--- Singleton Example ---");

            // 🔹 Private Constructor (via Singleton)
            Logger log1 = Logger.GetInstance();
            log1.Log("Application started.");

            Logger log2 = Logger.GetInstance();
            log2.Log("Another log entry.");

            Console.WriteLine("\nAre both logger instances same? " + (log1 == log2));
        }
    }
}
