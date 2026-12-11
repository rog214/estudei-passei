namespace EstudeiPassei.Api.Services;

public static class EmailTemplates
{
    public static string GerarTemplateRedefinicaoSenha(string nomeUsuario, string emailUsuario, string linkRecuperacao, int anoAtual)
    {
        var nomeExibicao = string.IsNullOrWhiteSpace(nomeUsuario) 
            ? emailUsuario.Split('@')[0] 
            : nomeUsuario;

        return $@"
<div style='font-family: ""Inter"", ""Helvetica Neue"", Helvetica, Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 40px 20px; background-color: #f8f9fc; border-radius: 10px;'>
    <div style='text-align: center; margin-bottom: 30px;'>
        <h1 style='color: #0d0f1a; margin: 0; font-size: 28px; font-weight: 800; letter-spacing: -1px;'>EstudeiPassei</h1>
    </div>
    <div style='background-color: #ffffff; padding: 40px; border-radius: 12px; box-shadow: 0 4px 16px rgba(0,0,0,0.05);'>
        <h2 style='color: #0d0f1a; margin-top: 0; margin-bottom: 20px; font-size: 20px;'>Recuperação de Senha</h2>
        <p style='color: #5c6680; margin-bottom: 16px; font-size: 16px; line-height: 1.6;'>Olá, <strong>{nomeExibicao}</strong>.</p>
        <p style='color: #5c6680; margin-bottom: 24px; font-size: 16px; line-height: 1.6;'>Recebemos uma solicitação para redefinir a senha da sua conta no EstudeiPassei. Se foi você, basta clicar no botão abaixo para criar uma nova senha:</p>
        
        <div style='text-align: center; margin-bottom: 24px;'>
            <a href='{linkRecuperacao}' style='display: inline-block; padding: 14px 28px; background-color: #3d634d; color: #ffffff; text-decoration: none; border-radius: 8px; font-weight: 600; font-size: 16px;'>Redefinir Minha Senha</a>
        </div>
        
        <p style='color: #5c6680; margin-bottom: 16px; font-size: 14px; line-height: 1.5;'><em>Este link é válido por 1 hora.</em></p>
        
        <hr style='border: none; border-top: 1px solid #e8ecf5; margin: 30px 0;' />
        <p style='color: #9aa1b8; font-size: 14px; margin-bottom: 0;'>Se você não solicitou esta redefinição, apenas ignore este e-mail. Nenhuma alteração será feita na sua conta.</p>
    </div>
    <div style='text-align: center; margin-top: 20px;'>
        <p style='color: #9aa1b8; font-size: 12px;'>© {anoAtual} EstudeiPassei. Todos os direitos reservados.</p>
    </div>
</div>";
    }
}
