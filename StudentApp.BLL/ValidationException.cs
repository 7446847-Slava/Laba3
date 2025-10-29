using System;

namespace StudentApp.BLL
{
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}