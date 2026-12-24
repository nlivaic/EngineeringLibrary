using Microsoft.AspNetCore.Authentication;

namespace EngineeringLibrary.Api.Tests.Helpers;

public class TestAuthenticationOptions : AuthenticationSchemeOptions
{
    // Transfer values from host builder to authentication handler:
    // role names etc...
}
