using System;
namespace Services.Exceptions.CategoryServiceException
{
	public class CategoryNotFoundException: Exception
	{
        public CategoryNotFoundException() { }

        public CategoryNotFoundException(string message)
        : base(message) { }

        public CategoryNotFoundException(string message, Exception inner)
        : base(message, inner) { }
    }
}

