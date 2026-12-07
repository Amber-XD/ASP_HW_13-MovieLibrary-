using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Bll.MapperProfile;
using Bll.Service;
using DLL.Context;
using DLL.Repository;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using UI.MapperProfile;
using UI.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling =
            JsonNumberHandling.Strict;
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

#region auth

//builder.Services.AddOpenApi(options =>
//{
//    options.AddDocumentTransformer((document, context, cancellationToken) =>
//    {
//        document.Components ??= new OpenApiComponents();

//        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
//        {
//            ["Bearer"] = new OpenApiSecurityScheme
//            {
//                Type = SecuritySchemeType.Http,
//                Scheme = "bearer",
//                BearerFormat = "JWT",
//                Description = "Enter JWT token"
//            }
//        };

//        foreach (var operation in document.Paths.Values
//                     .SelectMany(path => path.Operations))
//        {
//            operation.Value.Security ??= [];

//            operation.Value.Security.Add(new OpenApiSecurityRequirement
//            {
//                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
//            });
//        }

//        return Task.CompletedTask;
//    });
//});

#endregion

// Додаємо контекст бази даних та налаштовуємо підключення до SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Додаємо Identity та налаштовуємо параметри пароля 
builder.Services.AddIdentityCore<User>(options =>
{
    //Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    //User settings
    options.SignIn.RequireConfirmedEmail = false;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

//Реєструємо IdentitySeeder як сервіс для ініціалізації ролей у базі даних
builder.Services.AddScoped<IdentitySeeder>();

// Додаємо аутентифікацію з використанням JWT
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; //Вимикаємо автоматичне відображення стандартних JWT-клеймів на клейми .NET
                                          // Налаштовуємо параметри валідації токенів
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // Перевіряємо видавця токена
            ValidateAudience = true, // Перевіряємо аудиторію токена
            ValidateLifetime = true, // Перевіряємо термін дії токена
            ValidateIssuerSigningKey = true, // Перевіряємо підпис токена
            ValidIssuer = builder.Configuration["JWT:issuer"], // Встановлюємо допустимого видавця токена
            ValidAudience = builder.Configuration["JWT:audience"], //Встановлюємо допустиму аудиторію токена
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:key"])),
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero,

            NameClaimType = JwtRegisteredClaimNames.UniqueName,
        };
    });

//Додаємо авторизацію
builder.Services.AddAuthorization(option =>
{
    option.AddPolicy("Manage Catalog", policy =>
    {
        policy.RequireAuthenticatedUser(); // Встановлюмо вимогу , що користувач має бути автентифікованим
        policy.RequireRole("Admin"); // Встановлюємо вимогу , що користувач має мати роль "Admin"
        policy.RequireClaim("sub"); // Встановлюємо вимогу , що користувач повинен мати клейм "sub"(ідентифікатор користувача)
        policy.RequireClaim("subRole", "HR"); // Встановлюємо вимогу , що користувач повинен мати клейм "subRole" зі значенням "HR"
    });

    option.AddPolicy("User Policy", policy =>
    {
        policy.RequireAuthenticatedUser(); // Встановлюмо вимогу , що користувач має бути автентифікованим
        policy.RequireRole("User"); // Встановлюємо вимогу , що користувач має мати роль User
        policy.RequireClaim("sub"); // Встановлюємо вимогу , що користувач повинен мати клейм "sub"(ідентифікатор користувача)
    });

    option.AddPolicy("PublishMoviePolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
            context.User.IsInRole("Admin") ||
            (context.User.IsInRole("Manager") && context.User.HasClaim("permission", "movies.publish"))
        );
    });

});

builder.Services.AddValidatorsFromAssemblyContaining<CreateMovieRequestValidator>();

builder.Services.AddTransient<MovieRepository>();
builder.Services.AddTransient<IdentityAuthService>();
builder.Services.AddTransient<JwtTokenService>();
builder.Services.AddTransient<MovieService>();

builder.Services.AddScoped<IdentityRegisterRequestValidator>();
builder.Services.AddScoped<ChangePasswordValidator>();
builder.Services.AddScoped<RefreshTokenValidator>();

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddScoped<IdentityAuthService>();
builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();

builder.Services.AddScoped<IMovieCommentService, MovieCommentService>();
builder.Services.AddScoped<IMovieCommentRepository, MovieCommentRepository>();

builder.Services.AddValidatorsFromAssemblyContaining<IdentityRegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ChangePasswordValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RefreshTokenValidator>();

builder.Services.AddAutoMapper(opt =>
{
    opt.AddProfile<RequestResponseProfile>();
    opt.AddProfile<DtoMapperProfile>();
    opt.AddProfile<MovieProfile>();
});

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

var app = builder.Build();
//app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseCors("ReactClient");

app.UseAuthentication(); // 1 додаємо middleware для аутентифікації (перевірка пароля) 
app.UseAuthorization(); // 2 додаємо middleware для авторизації (перевірка прав доступу)
app.MapControllers();

//Add seeder for roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var seeder = services.GetRequiredService<IdentitySeeder>();
    await seeder.SeedRolesAsync();
}

app.Run();