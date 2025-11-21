using System;

namespace StudentRegistryApp.Domain
{
    public class DomainValidationException : Exception
    {
        public DomainValidationException(string message) : base(message) { }
    }
}
