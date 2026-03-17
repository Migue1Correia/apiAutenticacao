
using apiAutenticacao.Data;
using apiAutenticacao.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

namespace apiAutenticacao
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<UsuarioService>();
            builder.Services.AddScoped<EnderecoService>();
            builder.Services.AddScoped<TokenService>();


            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),

                };

            });

            // Adiciona o serviço de autorização para proteger as rotas da API e garantir que apenas usuários autenticados possam acessar determinados recursos. A autorização é um processo que verifica se o usuário tem permissão para acessar um recurso específico com base em suas credenciais e permissões.

            builder.Services.AddAuthorization();


            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppDbContext>(
                options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                );




            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            // O middleware de autenticação é responsável por verificar a autenticidade do token JWT enviado pelo cliente em cada requisição. Ele valida o token, extrai as informações do usuário e garante que o usuário esteja autenticado antes de permitir o acesso aos recursos protegidos da API.
            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
