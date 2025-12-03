using Project.Bll.DependencyResolvers;
using Project.Validatior.Validators;
using Project.WebApi.MapperResolvers;
using static Project.Bll.Delegates.ErrorHandlerDelegate;



namespace Project.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContextService(); //context classının middleware eklenmesi 
            builder.Services.AddRepositoryService(); // repository servisinin middleware eklenmesi
            builder.Services.AddManagerService(); //manager servisinin middleware eklenmesi 
            builder.Services.AddDtoMapperService();
            builder.Services.AddVmMapperService();
            builder.Services.AddSingleton<ErrorHandler>((ex, context) =>
            {
                Console.WriteLine($"Hata oluştu: {context} => {ex.Message}");
            });
           


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}