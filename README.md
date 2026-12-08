# Backend_CrochesDaIda

## Autenticação

A API usa tokens JWT Bearer. Todas as rotas de negócio exigem autenticação; ficam públicas somente `POST /api/auth/register` e `POST /api/auth/login`. `GET /api/auth/me` devolve o usuário do token atual.

Configure estes valores por variáveis de ambiente ou secret store antes de iniciar a API:

- `Jwt__Key`: chave aleatória secreta com pelo menos 32 bytes. Não coloque a chave real no repositório.
- `Jwt__Issuer`: emissor esperado pelo backend.
- `Jwt__Audience`: público esperado pelo backend.
- `Jwt__ExpiresMinutes`: duração do token em minutos (opcional; padrão 60).
- `Auth__BootstrapKey`: segredo temporário para autorizar o primeiro cadastro. Configure-o fora do repositório e remova-o após criar a conta inicial.

Exemplo para gerar uma chave local com OpenSSL: `openssl rand -base64 48`. Configure a saída como `Jwt__Key` no ambiente de desenvolvimento. Produção deve usar um secret store e HTTPS.

Após aplicar as migrações, crie a primeira conta com `POST /api/auth/register`:

```json
{
  "username": "ida",
  "password": "uma-senha-forte-com-12-ou-mais-caracteres",
  "bootstrapKey": "segredo-temporario-configurado-no-servidor"
}
```

Esse endpoint é apenas para o cadastro inicial: exige a chave temporária e, depois que existir uma conta, novos cadastros retornam `409 Conflict`. A senha precisa ter de 12 a 128 caracteres e é armazenada como hash. Login recebe `username` e `password`, e responde com `accessToken`, `tokenType` e `expiresAt`. Envie o token nas chamadas protegidas usando `Authorization: Bearer <accessToken>`. Login e cadastro inicial têm limite de 10 chamadas por minuto por endereço IP.

O projeto não oferece recuperação de senha, troca de senha, criação de contas adicionais, refresh token ou revogação imediata de tokens. O token emitido permanece válido até expirar.
