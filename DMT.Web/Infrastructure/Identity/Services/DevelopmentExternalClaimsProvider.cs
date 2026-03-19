using DMT.Web.Infrastructure.Identity.Claims;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Services;

public sealed class DevelopmentExternalClaimsProvider : IExternalClaimsProvider
{
    public ExternalClaims GetClaims(ClaimsPrincipal claimsPrincipal)
    {

        return new ExternalClaims
        {
            Uid = "test",
            FirstName = "Timothy",
            LastName = "Harris",
            PersonaType = "test",
            Rank = null,
            Service = null,
            Organization = "test",
            Suborganization = "test",
            Division = null,
            JobTitle = null,
            EmailAddress = "timothyharris85@gmail.com",
            PhoneNumber = null
        };

        //return new ExternalClaims
        //{
        //    Uid = "1457993117.CTR",
        //    FirstName = "Chris",
        //    LastName = "MacDonald",
        //    PersonaType = "CTR",
        //    Rank = null,
        //    Service = "D",
        //    Organization = "OSD",
        //    Suborganization = "CAPE",
        //    Division = "DASH",
        //    JobTitle = "Sr. Software Developer",
        //    EmailAddress = "christopher.j.macdonald5.ctr@mail.mil",
        //    PhoneNumber = "(571) 372-4223"
        //};
    }
}
