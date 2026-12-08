# Tecnologias e arquitetura

- C# e .NET 10: linguagem/runtime do núcleo.
- .NET MAUI: app Android do vendedor.
- ASP.NET Core Razor Pages: painel administrativo.
- Minimal API: endpoints para produtos, clientes, promoções, rotas e pedidos.
- xUnit: testes automatizados das regras de domínio.
- VS Code: editor; extensões C# Dev Kit e .NET MAUI recomendadas.
- Persistência atual: arquivo JSON local no servidor de demonstração; arquivo fica ignorado pelo Git.
- Persistência indicada para operação: SQLite em piloto de um servidor ou PostgreSQL para vários usuários e hospedagem.

## Camadas

- Core: entidades e regras reutilizadas.
- Web: páginas Razor, API HTTP e armazenamento de demonstração.
- Mobile: interface e dados locais do vendedor.
- Tests: verifica preço, entrega, validação e transições de status.

## Próximas decisões antes de publicar

Escolher hospedagem e banco, configurar HTTPS, identidade/login, autorização por perfil, sincronização offline com resolução de conflitos, backups e política de privacidade. Não publicar serviço de demonstração sem esses controles.
