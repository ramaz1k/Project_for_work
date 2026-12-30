using CourseHub.Applicaion.Interfaces;
using CourseHub.Infrastructure.Data;
using CourseHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using CourseHub.Applicaion.Services;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));



builder.Services.AddScoped<IStudentRepository,StudentRepository>();
builder.Services.AddScoped<ICourseRepository,CourseRepository>();
builder.Services.AddScoped<IEnrollmentRepository,EnrollmentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService,CourseService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





var app = builder.Build();
app.UseHttpsRedirection();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();

