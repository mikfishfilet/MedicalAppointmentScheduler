using System;

namespace MedicalAppointmentScheduler
{
    public class DoubleBookingException : Exception
    {
        public DoubleBookingException()
            : base("Appointment conflicts with an existing booking.") { }
        public DoubleBookingException(string message)
            : base(message) { }
        public DoubleBookingException(string message, Exception innerException)
            : base(message, innerException) { }
    }
    public class InvalidAppointmentTimeException : Exception 
    {
        public InvalidAppointmentTimeException()
            : base("Invalid appointment time.") { }
        public InvalidAppointmentTimeException(string message)
            : base(message) { }
        public InvalidAppointmentTimeException(string message, Exception InnerException)
            : base(message, InnerException) { }
    }
}
