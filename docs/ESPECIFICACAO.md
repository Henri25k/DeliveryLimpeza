# Especificação do DeliveryLimpeza

## Objetivo

Apoiar uma loja de produtos de limpeza com pedidos feitos por vendedores externos, cadastro de clientes, catálogo, promoções e planejamento de rotas.

## Perfis

- Administrador/lojista: mantém produtos, clientes, promoções, pedidos e rotas.
- Vendedor externo: consulta catálogo, cadastra clientes, registra pedidos e segue sua sequência de visitas.
- Cliente: nesta primeira versão, é cadastrado pelo vendedor; portal próprio não está incluído.

## Requisitos funcionais

1. Cadastrar, listar e atualizar produtos com nome, categoria, unidade, preço, estoque e situação.
2. Exibir ao menos dez produtos de limpeza para início da operação.
3. Cadastrar clientes com nome, telefone, endereço, bairro, cidade e UF.
4. Registrar pedido do cliente com itens e quantidades.
5. Calcular subtotal, entrega e total; validar estoque antes de confirmar.
6. Acompanhar o pedido em: aguardando confirmação, confirmado, em preparo, saiu para entrega, entregue ou cancelado.
7. Criar promoções com nome, percentual de desconto, produtos e período de vigência.
8. Criar rotas com nome, data, vendedor responsável e paradas em sequência.
9. Permitir ao vendedor criar cliente e pedido durante visita externa.
10. Registrar dados localmente quando o app estiver sem conexão, com indicação de que aguardam sincronização.

## Requisitos não funcionais

- Interface em português, responsiva e simples para uso em celular.
- Dados persistentes no servidor web; armazenamento local no app.
- Proteção de dados de clientes, autenticação e autorização por perfil antes da produção.
- API publicada somente em HTTPS; não guardar segredo no repositório.
- Preparar a troca do armazenamento JSON de demonstração por banco SQLite ou PostgreSQL.

## Escopo atual e pendências

O painel tem API de demonstração e persistência em JSON local. O app é um protótipo offline com catálogo, cadastro e pedido local. A sincronização da venda/cliente/rota entre dispositivos requer publicar a API com HTTPS e autenticar os vendedores. Promoções e rotas estão cadastradas no painel; desconto no carrinho, mapa e cálculo automático da melhor rota são próximos passos.
