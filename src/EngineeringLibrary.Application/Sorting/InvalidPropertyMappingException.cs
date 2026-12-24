using System;

namespace EngineeringLibrary.Application.Sorting;

public class InvalidPropertyMappingException : Exception
{
    public InvalidPropertyMappingException(string message)
        : base(message)
    {
    }
}
