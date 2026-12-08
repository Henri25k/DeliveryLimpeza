# DeliveryLimpeza

Protótipo de sistema de vendas e entrega de produtos de limpeza, com app de vendedor externo e painel web.

## Projetos

- DeliveryLimpeza.Mobile: aplicativo Android .NET MAUI para vendedor consultar catálogo, cadastrar cliente, montar pedido e consultar sua rota.
- DeliveryLimpeza.Web: painel administrativo ASP.NET Core Razor Pages e API para gerenciar catálogo, clientes, promoções, pedidos e rotas.
- DeliveryLimpeza.Core: modelos e regras de cálculo/status compartilhados em C#.
- DeliveryLimpeza.Tests: testes xUnit das regras de negócio.

## Requisitos de desenvolvimento

.NET SDK 10, workload .NET MAUI, Android SDK e JDK 21 para compilar/rodar o Android. Use Visual Studio Code com extensões C# Dev Kit e .NET MAUI.

## Abrir no VS Code

Abra a pasta DeliveryLimpeza no VS Code. Para rodar o painel:

    dotnet run --project .\DeliveryLimpeza.Web\DeliveryLimpeza.Web.csproj

Use o endereço local informado pelo terminal. Para compilar o Android com emulador ligado:

    dotnet build .\DeliveryLimpeza.Mobile\DeliveryLimpeza.Mobile.csproj -t:Run -f net10.0-android

Executar testes:

    dotnet test .\DeliveryLimpeza.Tests\DeliveryLimpeza.Tests.csproj

## Especificação

Veja docs/ESPECIFICACAO.md, docs/REGRAS-DE-NEGOCIO.md, docs/FLUXOS.md, docs/TECNOLOGIAS.md e docs/TESTES.md.

## Estado desta versão

O painel e os endpoints trabalham com arquivo JSON local ignorado pelo Git. O app permite registrar clientes, montar pedidos e consultar uma rota de demonstração no próprio aparelho. A integração do app com o painel e a distribuição da rota ao vendedor dependem de publicar a API com HTTPS e configurar autenticação. O mapa/ordenação automática da rota e o processamento de pagamento não fazem parte desta versão.

Antes de publicar para clientes reais: habilite login e permissões por vendedor/administrador, use HTTPS, configure base de dados SQLite/PostgreSQL, faça backup e proteja os dados pessoais. Não inclua senhas, tokens ou dados de clientes no repositório público.

## Enviar ao GitHub depois

No Prompt de Comando, entre na pasta e substitua SEU_USUARIO pelo seu nome do GitHub e REPOSITORIO pela URL/repositório vazio que você criar:

    cd /d "%USERPROFILE%\Desktop\DeliveryLimpeza"
    git init
    git add .
    git commit -m "Cria projeto DeliveryLimpeza"
    git branch -M main
    git remote add origin https://github.com/SEU_USUARIO/REPOSITORIO.git
    git push -u origin main

O arquivo de dados local em App_Data e os arquivos de compilação estão ignorados pelo Git. Nunca inclua tokens ou dados reais de clientes no repositório.
