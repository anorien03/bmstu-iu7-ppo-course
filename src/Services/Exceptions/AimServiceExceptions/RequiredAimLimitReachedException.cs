using System;
namespace Services.Exceptions.AimServiceExceptions
{
	public class RequiredAimLimitReachedException: Exception
	{
        public RequiredAimLimitReachedException() { }

        public RequiredAimLimitReachedException(string message)
        : base(message) { }

        public RequiredAimLimitReachedException(string message, Exception inner)
        : base(message, inner) { }
    }
}

