# Regras de negócio

## Produtos e estoque

- Preço não pode ser negativo; estoque não pode ser negativo.
- Quantidade de item precisa ser maior que zero.
- Pedido não pode avançar se o produto estiver inativo ou sem estoque suficiente.
- Ao criar pedido, a quantidade é reservada no estoque de demonstração.
- Ao cancelar pedido antes da entrega, os itens retornam ao estoque.

## Preço e entrega

- Subtotal é a soma do preço vigente do produto multiplicado pela quantidade.
- A entrega custa R$ 8,90 quando subtotal for inferior a R$ 150,00.
- A entrega é gratuita para subtotal igual ou superior a R$ 150,00.
- Promoções têm desconto percentual de 1% a 100% e datas de início/fim válidas.
- O desconto no carrinho não é aplicado nesta versão; a função de cálculo percentual já existe no núcleo compartilhado.

## Pedido e status

- Nome, telefone, endereço e pelo menos um item são obrigatórios.
- Fluxo permitido: aguardando confirmação → confirmado → em preparo → saiu para entrega → entregue.
- Pedido pode ser cancelado até antes de sair para entrega.
- Status entregue e cancelado são finais.

## Clientes e rotas

- Novo cliente exige nome e telefone.
- Rota exige nome, vendedor, data e ao menos uma parada.
- Ordem das paradas é a ordem informada pelo administrador.
- Mapa e otimização de percurso não estão implementados.
