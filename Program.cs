using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MinimalApi.Home;
using MinimalApi.Infra.Database;
using MinimalApi.User;
using MinimalApi.Veiculo;

var builder = WebApplication.CreateBuilder(args);

#region Builder
builder.Services.AddScoped<IAdminServices, AdminServices>();
builder.Services.AddScoped<IVeiculoServices, VeiculoServices>();
#region Builder/Auth
string MakeJwt(Admin user)
{
    var seed = builder.Configuration.GetSection("Jwt:Key").Value ?? "";
    if (string.IsNullOrEmpty(seed) || string.IsNullOrWhiteSpace(seed)) return string.Empty;
    //
    var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(seed));
    var credentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);
    var claims = new List<Claim>
    {
        new Claim("Email", user.Email),
        new Claim("Profile", user.Profile)
    };
    var token = new JwtSecurityToken(
        expires: DateTime.Now.AddDays(10),
        signingCredentials: credentials,
        claims: claims
    );
    return new JwtSecurityTokenHandler().WriteToken(token);
}
builder.Services
    .AddAuthentication(option =>
    {
        option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(option =>
    {
        var key = builder.Configuration.GetSection("Jwt:Key").Value ?? "";
        option.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateIssuer = false,
            ValidateAudience = false,
        };
    });
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
#endregion
//Configuring Database
builder.Services.AddDbContext<DatabaseContext>(options =>
{
    string connectionString = builder.Configuration.GetConnectionString("mysql")
                    ?? throw new InvalidOperationException("Connection string 'mysql' not found in configuration.");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

//Configuring Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token assim: 'Bearer {seu-token-aqui}' "
    });

    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();
#endregion

#region API/Endpoints gerais
app.MapGet("/", (HttpContext context) =>
{
    var hostAddress = $"{context.Request.Scheme}://{context.Request.Host}";
    return Results.Json(new HomeView(hostAddress));
}).AllowAnonymous().WithTags("Home");

app.MapPost("/login", ([FromBody] LoginDTO loginDTO, IAdminServices adminServices) =>
{
    var admin = adminServices.Login(loginDTO);
    if ( admin is null)
        return Results.Unauthorized();
    string token = MakeJwt(admin);
    return Results.Ok(new AdminLoggedDTO
    {
        Email = admin.Email,
        Perfil = admin.Profile,
        Token = token
    });
}).AllowAnonymous().WithTags("Login");

#endregion

#region API/Endpoints Veiculo

//Create
app.MapPost("/veiculos", ([FromBody] CriarVeiculoInputDTO inputDTO, IVeiculoServices veiculoServices) =>
{
    // Use the service to create and persist the vehicle
    var veiculo = new Veiculo()
    {
        Nome = inputDTO.Nome,
        Marca = inputDTO.Marca,
        Ano = inputDTO.Ano,
    };
    veiculo = veiculoServices.Incluir(veiculo);
    return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
}).RequireAuthorization().WithTags("Veículos");
//Read
app.MapGet("/veiculos", (IVeiculoServices veiculoServices, [FromQuery] int pagina=1, [FromQuery] string filtro="") =>
{
    var veiculos = veiculoServices.Todos(10, pagina, filtro);
    return Results.Ok(veiculos);
}).RequireAuthorization().WithTags("Veículos");
app.MapGet("/veiculos/{id}", ([FromRoute] int id, IVeiculoServices veiculoServices) =>
{
    var veiculo = veiculoServices.BuscaPorId(id);
    if (veiculo is null)
    {
        return Results.NotFound($"Veículo com ID {id} não encontrado.");
    }
    return Results.Ok(veiculo);
}).WithTags("Veículos");
//Update
app.MapPut("/veiculos/{id}", ([FromRoute] int id, [FromBody] CriarVeiculoInputDTO inputDTO, IVeiculoServices veiculoServices) =>
{
    var veiculoExistente = veiculoServices.BuscaPorId(id);
    if (veiculoExistente is null)
    {
        return Results.NotFound($"Veículo com ID {id} não encontrado.");
    }
    veiculoExistente.Nome = inputDTO.Nome;
    veiculoExistente.Marca = inputDTO.Marca;
    veiculoExistente.Ano = inputDTO.Ano;
    var veiculoAtualizado = veiculoServices.Atualizar(veiculoExistente);
    return Results.Ok(veiculoAtualizado);
}).RequireAuthorization().WithTags("Veículos");
//Delete
app.MapDelete("/veiculos/{id}", ([FromRoute] int id, IVeiculoServices veiculoServices) =>
{
    var veiculoExistente = veiculoServices.BuscaPorId(id); 
    if (veiculoExistente is null)
    {
        return Results.NotFound($"Veículo com ID {id} não encontrado.");
    }
    var sucesso = veiculoServices.Excluir(veiculoExistente);
    if (sucesso)
    {
        return Results.Ok($"Veículo com ID {id} excluído com sucesso.");
    }
    return Results.StatusCode(500);
}).RequireAuthorization().WithTags("Veículos");
#endregion

#region App{}
//initializing Swagger
app.UseSwagger();
app.UseSwaggerUI();

//Jwt
app.UseAuthentication();
app.UseAuthorization();

//
app.Run();
#endregion