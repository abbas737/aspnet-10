using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Data;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Mapping;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Services;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
      options => {
          options.SwaggerDoc("v1",
          new OpenApiInfo
          {
              Version = "v1",
              Title = "TaskFlow API",
              Description = "This API",
              Contact = new OpenApiContact
              {
                  Name = "TaskFlow Team",
                  Email = "support@taskflow.com"
              },
              License = new OpenApiLicense
              {
                  Name = "MIT License",
                  Url = new Uri("https://opensource.org/license/mit")
              }
          });

          var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
          var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
          if (File.Exists(xmlPath))
          {
              options.IncludeXmlComments(xmlPath);
          }
      }
    );



var connectionString = builder.Configuration.GetConnectionString("DefaultConnectionString");
builder.Services.AddDbContext<TaskFlowDBContext>(
    options => options.UseSqlServer(connectionString)
    );

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskItemService, TaskItemService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(
        options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskFlow API v1");
            options.RoutePrefix = string.Empty;
        }
        );
    app.UseSwagger();
   
}

app.UseAuthorization();

app.MapControllers();

app.Run();
