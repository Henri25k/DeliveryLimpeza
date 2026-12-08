# Plano de testes

## Automatizados incluídos (xUnit)

- Entrega grátis a partir de R$ 150,00 e taxa abaixo desse valor.
- Pedido exige cliente e itens.
- Quantidade zero é rejeitada.
- Transições válidas e inválidas do pedido.
- Cálculo de percentual com arredondamento em centavos.

Rodar pelo terminal do VS Code:

    dotnet test .\DeliveryLimpeza.Tests\DeliveryLimpeza.Tests.csproj

## Testes manuais para próxima etapa

- Cadastrar produto com preço negativo e estoque negativo: deve rejeitar.
- Criar cliente sem nome ou telefone: deve rejeitar.
- Tentar pedido com estoque insuficiente: deve rejeitar e não alterar estoque.
- Criar pedido válido e conferir valores e estoque.
- Cancelar pedido e conferir reposição do estoque.
- Confirmar promoção com desconto e verificar preço final no app.
- Criar rota e verificar vendedor, data e ordem das paradas.
- Testar app sem internet, reconectar e sincronizar sem duplicar pedido.
- Testar acesso como administrador e vendedor depois da autenticação.
- Conferir layout em tela pequena e acessibilidade dos botões.
