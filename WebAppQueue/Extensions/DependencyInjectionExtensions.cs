namespace WebAppQueue.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddPemHeartService(this IServiceCollection services)
    {
        // rejestrujemy serwis jako singleton, bo chcemy mieć tylko jedną instancję

        return services;
    }
}
