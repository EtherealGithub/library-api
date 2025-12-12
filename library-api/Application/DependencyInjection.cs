using library_api.Application.Interfaces;
using library_api.Application.Mappings;
using library_api.Application.Services;

namespace library_api.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services) //AutoMapper.Extensions.Microsoft.DependencyInjection
        {
            services.AddAutoMapper(typeof(MappingProfile));

            services.AddScoped<IBookService, BookService>();
            services.AddScoped<ILoanService, LoanService>();

            return services;
        
        }
    }
}
