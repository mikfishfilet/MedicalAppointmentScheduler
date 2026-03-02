using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace MedicalAppointmentScheduler
{
    internal static class Program
    {
        private static void Main()
        {
            // Create a var of your AppointmentScheduler class and initialize as new()
            var scheduler = new AppointmentScheduler();

            // Boilerplate to welcome the end user
            Console.WriteLine("=== Medical Appointment Scheduler ===");
            bool running = true;
            while (running)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Add Appointment");
                Console.WriteLine("2. Cancel Appointment");
                Console.WriteLine("3. Reschedule Appointment");
                Console.WriteLine("4. List All Appointments");
                Console.WriteLine("5. List by Provider");
                Console.WriteLine("6. List by Day");
                Console.WriteLine("7. Exit");
                Console.Write("Choose: ");
                switch ((Console.ReadLine() ?? "").Trim())
                {
                    // For cases 1-6, call the appropriate method
                    // Every case needs a break; statement
                    case "1":
                        AddAppointmentMenu(scheduler);
                        break;
                    case "2":
                        CancelAppointmentMenu(scheduler);
                        break;
                    case "3":
                        RescheduleAppointmentMenu(scheduler);
                        break;
                    case "4":
                        ListAllMenu(scheduler);
                        break;
                    case "5":
                        ListByProviderName(scheduler);
                        break;
                    case "6":
                        ListByDayMenu(scheduler);
                        break;
                    case "7":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Option.");
                        break;

                }
            }
            // leave the user a Goodbye Message
            Console.WriteLine("Goodbye!");



        }
        // ---------- Menus ----------
        private static void AddAppointmentMenu(AppointmentScheduler scheduler)
        {
            try
            {
                var id = Prompt("Appointment ID: ");
                var patient = Prompt("Patient Name: ");
                var provider = Prompt("Provider Name: ");
                var start = PromptDateTime("Start (yyyy-MM-dd HH:mm): ");
                var end = PromptDateTime("End (yyyy-MM-dd HH:mm): ");
                var room = Prompt("Room: ");

                var appointment = new Appointment(id, patient, provider, start, end, room);
                scheduler.Add(appointment);
                Console.WriteLine("Appointment was added successfully.");
            }
            catch (DoubleBookingException ex)
            {
                Console.WriteLine($"Double booking error: {ex.Message}");
            }
            catch (InvalidAppointmentTimeException ex)
            {
                Console.WriteLine($"Invalid time: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        private static void CancelAppointmentMenu(AppointmentScheduler scheduler)
        {
            // Create a Try Catch block that prompts a user for an ID 
            // Inside the try block, log an exception and write to the console that there was an error
            try
            {
                var id = Prompt("Enter appointment ID to cancel: ");

                if (scheduler.Cancel(id))
                {
                    Console.WriteLine("Appointment cancelled.");
                }
                else
                {
                    Console.WriteLine("Appoitment not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cancelling appointment {ex.Message}");
            }
        }
        private static void RescheduleAppointmentMenu(AppointmentScheduler scheduler)
        {
            try
            {
                var id = Prompt("Enter appointment ID to reschedule: ");
                var newStart = PromptDateTime("New Start (yyyy-MM-dd HH:mm): ");
                var newEnd = PromptDateTime("New End (yyyy-MM-dd HH:mm): ");

                scheduler.Reschedule(id, newStart, newEnd);

                Console.WriteLine("Appointment rescheduled successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Appointment not found: {ex.Message}");
            }
            catch (DoubleBookingException ex)
            {
                Console.WriteLine($"Double booking error: {ex.Message}");
            }
            catch (InvalidAppointmentTimeException ex)
            {
                Console.WriteLine($"Invalid time: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        private static void ListAllMenu(AppointmentScheduler scheduler)
        {
            // Convert all the appointments into the scheduler into a list and store this in a var
            // if the list is empty, report this to the user and return
            // if not, use a foreach to write the contents of the list below
            var list = scheduler.All().ToList();

            if (!list.Any())
            {
                Console.WriteLine("No appointments found.");
                return;
            }
            Console.WriteLine("\n --- All Appointments ---");

            foreach (var appt in list)
            {
                Console.WriteLine(appt);
            }
        }
        private static void ListByProviderName(AppointmentScheduler scheduler)
        {
            var provider = Prompt("Enter provider name: ");

            var list = scheduler.ListByProvider(provider).ToList();
            if (!list.Any())
            {
                Console.WriteLine("No Appointments found for that provider.");
                return;
            }
            Console.WriteLine($"\n--- Appointments for {provider} ---");

            foreach (var appt in list)
            {
                Console.WriteLine(appt);
            }
        }
        private static void ListByDayMenu(AppointmentScheduler scheduler)
        {
            var day = PromptDateTime("Enter date (yyyy-MM-dd HH:mm): ").Date;

            var list = scheduler.ListByDay(day).ToList();
            if (!list.Any())
            {
                Console.WriteLine("No appointments found for that day.");
                return;
            }
            Console.WriteLine($"\n--- Appointments on {day:yyyy-MM-dd} ---");
            foreach (var appt in list)
            {
                Console.WriteLine(appt);
            }
        }
        // ---------- Helpers ----------
        private static string Prompt(string label)
        {
            Console.Write(label);
            var s = Console.ReadLine() ?? "";
            return s.Trim();
        }
        private static DateTime PromptDateTime(string label)
        {
            Console.Write(label);
            var s = Console.ReadLine();
            if (!DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                throw new ArgumentException("Invalid date/time format. Use yyyy-MM-dd HH:mm (e.g., 2025-11-15 09:30).");

            return dt;
        }

    }

}