using apiAutenticacao.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace apiAutenticacao.Services
{
    // Classe responsável por gerar o toker JWT
    // JWT = JSON Web Token
    public class TokenService
    {
        // Interface que permite acessar o appsettings.json
        private readonly IConfiguration _configuration;

        // ================= CONSTRUTOR =================
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //MÉTODO: GERAR TOKEN JWT
        // Cria e retorna um token com base nas configurações do sistema

        // O token é uma string que representa as informações do usuário e as credenciais de acesso
        public string GerarToken(Usuario usuario)
        {
            // a exclamaçã(!) diz que não vai ser nulo
            // Chave secreta usada para assinar o token (segurança)
            string chaveSecreta = _configuration["Jwt:Key"]!;

            // Quem está emitindo o token (sua API)
            string issuer = _configuration["Jwt:Issuer"]!;

            // Para quem o token é válido (cliente/usuário)
            string audience = _configuration["Jwt:Audience"]!;

            // Tempo de expiração do token
            int expiracaoHoras = int.Parse(_configuration["Jwt:ExpireHours"]!);

            // Converte a chave secreta em bytes para criar a chave de segurança pois o algoritimo da assinatura precisa de uma chave em formato de bytes
            var chaveBytes = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveSecreta));

            // Definimos as credeciais de assinatura usando a chave e o algoritmo de hash (HMAC SHA256)
            var credenciais = new SigningCredentials(chaveBytes, SecurityAlgorithms.HmacSha256);

            // Definimos as claims (informações do usuário) que serão incluídas no token. As claims são usadas para armazenar informações sobre o usuário, como email, nome e id. Essas informações podem ser usadas posteriormente para validar o token e autorizar o acesso a recursos protegidos.
            var cleims = new[]
            {
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim("Id", usuario.Id.ToString()),
                // O JwtRegisteredClaimNames é uma classe que contém constantes para os nomes das claims registradas no padrão JWT. A claim "Jti" (JWT ID) é usada para identificar de forma única o token, o que ajuda a evitar a reutilização de tokens antigos.
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Jti é um identificador único para o token, usado para evitar reutilização
            };

            // Montamos o token com todas as informações e configurações necessarias , como emissor, audiência, claims, data de expiração e credenciais de assinatura.

            JwtSecurityToken token = new JwtSecurityToken
                
                (
                    issuer: issuer,
                    audience: audience,
                    claims: cleims,
                    expires: DateTime.UtcNow.AddHours(expiracaoHoras),
                    signingCredentials: credenciais
                );
            string tokenString = new JwtSecurityTokenHandler().WriteToken(token); // Escreve o token em formato string para ser retornado ao cliente

            return tokenString;
        }
    }
}