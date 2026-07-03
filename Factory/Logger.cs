using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace Factory
{
    public static class Constants
    {
        public const double MAX_WEAR_LEVEL = 100.0;
        public const double EXCELLENT_CONDITION_THRESHOLD = 30.0;
        public const double GOOD_CONDITION_THRESHOLD = 70.0;

        public const double BUDGET_APPROVAL_LIMIT = 50000.0;

        public const double MOTOR_WEAR_WARNING = 80.0;//
        public const double BLADE_WEAR_WARNING = 70.0;
        public const double NEEDLE_WEAR_WARNING = 50.0;
        public const double THREAD_WEAR_WARNING = 40.0;
        public const double CONVEYOR_WEAR_WARNING = 80.0;
        public const double GEAR_WEAR_WARNING = 40.0;
        public const double SENSOR_WEAR_WARNING = 60.0;
        public const double POWER_SUPPLY_WEAR_WARNING = 40.0;
    }

    public static class Logger
    {
        public static void Info(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[INFO] {message}");
            Console.ResetColor();
        }

        public static void Warning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARNING] {message}");
            Console.ResetColor();
        }

        public static void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }

        public static void Success(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] {message}");
            Console.ResetColor();
        }
    }
}
