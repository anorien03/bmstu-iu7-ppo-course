using System;
namespace Services.Exceptions.AimServiceExceptions
{
	public class AimNotFoundException: Exception
	{
        public AimNotFoundException() { }

        public AimNotFoundException(string message)
        : base(message) { }

        public AimNotFoundException(string message, Exception inner)
        : base(message, inner) { }
    }
}

