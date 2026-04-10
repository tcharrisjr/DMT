using DMT.Web.Application.Common.Email;

namespace DMT.Web.Infrastructure.Email;

public static class EmailExtensions
{
    public static IServiceCollection AddEmailInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmtpSettings>(configuration.GetSection("SMTP"));
        services.AddTransient<IEmailSender, MailKitEmailSender>();

        return services;
    }
}
