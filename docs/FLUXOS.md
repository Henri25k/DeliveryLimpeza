# Fluxos principais

## Vendedor externo registra pedido

1. Abre a seção Pedido no app.
2. Informa cliente e endereço (ou escolhe um cliente salvo na seção Clientes).
3. Adiciona quantidades dos produtos ao carrinho.
4. Confere subtotal, taxa de entrega e total.
5. Registra o pedido. Na versão atual o pedido fica salvo apenas no aparelho e é marcado na tela como local.

## Vendedor cadastra cliente

1. Abre Clientes.
2. Informa nome, telefone, endereço, bairro e cidade.
3. Salva. O contato aparece na lista local e pode ser usado para preencher um novo pedido.

## Lojista cadastra produto ou promoção

1. Abre o painel Razor.
2. Usa Produto para cadastrar nome, categoria, preço e estoque.
3. Usa Promoção para informar título, percentual e validade.
4. Confere a lista e indicadores do painel.

## Lojista cria rota

1. Informa nome da rota, vendedor e data.
2. Digita uma parada por linha no formato Cliente | Endereço.
3. A sequência digitada define a ordem de visitas.
4. A rota aparece no painel. O app contém uma rota de demonstração; distribuição da rota do painel ainda depende da API HTTPS compartilhada.

## Operação do pedido no painel

1. O painel recebe um pedido criado pela API (outra integração).
2. O administrador avança os status na sequência de preparação e entrega.
3. Estoque é validado e atualizado pela API de pedidos.
