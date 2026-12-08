# Escopo de telas do frontend — Crochês da Ida

Documento de referência para desenhar e implementar o frontend a partir das funcionalidades atualmente registradas na API.

## Objetivo do sistema

Uma área administrativa para manter o catálogo e os cadastros auxiliares, registrar vendas por canal, acompanhar estoque e consultar resultados de vendas. O backend não possui autenticação; o frontend pode ser organizado como painel administrativo, mas login/perfis não têm suporte nesta API.

## Navegação sugerida

- **Visão geral** — resumo e gráficos de vendas.
- **Vendas** — listagem, filtros, detalhe, nova venda e cancelamento.
- **Produtos** — catálogo e estoque.
- **Coleções** — cadastro e manutenção.
- **Categorias** — cadastro e manutenção.
- **Canais de venda** — cadastro e manutenção.

## Telas

### 1. Visão geral

Exibir cartões com quantidade de vendas, descontos e valor total, além de gráficos por dia e por canal. Permitir selecionar data inicial e final.

- Dados: `GET /api/sales/summary?startDate=AAAA-MM-DD&endDate=AAAA-MM-DD`.
- O resumo considera somente vendas concluídas. O backend devolve totais gerais, agrupamento por canal e agrupamento por dia.
- Estado vazio: orientar o usuário a registrar uma venda ou ampliar o período.

### 2. Vendas

**Lista:** tabela com data, canal, status, subtotal, desconto e total. Filtros por período, canal e status; paginação de 20 por página (máximo 100).

- Dados: `GET /api/sales?page=1&pageSize=20&startDate=...&endDate=...&salesChannelId=...&status=Completed|Cancelled`.
- A resposta é paginada: `{ page, pageSize, totalCount, items }`.
- A listagem não inclui itens; abrir uma venda busca o detalhe.

**Nova venda:** formulário com canal ativo, data/hora, observações, desconto geral e uma ou mais linhas de produto (produto, quantidade e desconto da linha). Mostrar preço unitário, subtotal por linha, subtotal geral e total antes de salvar.

- Dados auxiliares: `GET /api/saleschannels` e `GET /api/products`.
- Envio: `POST /api/sales` com `salesChannelId`, `saleDate`, `items: [{ productId, quantity, discountAmount }]`, `discountAmount` e `notes`.
- O preço unitário é obtido pelo backend a partir do preço atual do produto; estoque é baixado atomicamente. Não solicitar preço unitário no formulário.
- Respeitar quantidade maior que zero, descontos não negativos e até duas casas decimais, desconto limitado ao valor da linha/subtotal e observações de até 750 caracteres.
- Tratar conflito (409) de produto indisponível ou estoque insuficiente e permitir corrigir a venda.

**Detalhe da venda:** exibir canal, data, status, observações, valores e itens (produto, quantidade, preço unitário, desconto e total). A ação “Cancelar venda” deve pedir confirmação e chamar `PATCH /api/sales/{id}/cancel`.

- Cancelamento restaura automaticamente o estoque. Venda cancelada não pode ser alterada; cancelamento repetido retorna conflito.
- Edição de venda: `PUT /api/sales/{id}` atualiza canal, data, desconto geral e observações. A tela não deve prometer edição dos itens, pois não há fluxo de atualização dos itens da venda registrado na API.

### 3. Produtos e estoque

**Lista:** nome, descrição, categoria, coleção, preço, disponibilidade e estoque. A API atual não traz nomes de categoria/coleção na lista, então o frontend pode resolver os nomes com os cadastros auxiliares e cruzar pelos IDs.

**Cadastro/edição:** nome, descrição, altura, largura, peso, preço, disponível para venda, estoque inicial (somente criação), coleção e categoria.

- Rotas: `GET/POST /api/products`, `GET/PUT/DELETE /api/products/{id}`.
- Estoque: `PATCH /api/products/{id}/stock` com `{ "stockQuantity": n }`.
- Regras para o formulário: nome obrigatório; dimensões, peso e preço maiores que zero; estoque não negativo; categoria existente. Coleção também deve ser escolhida, embora a API não valide explicitamente sua existência antes de persistir.
- Ao editar estoque, usar a rota específica de estoque. A atualização geral do produto não aceita `stockQuantity`.
- Não excluir produto silenciosamente: produto referenciado por venda pode não ser removível por restrição do banco; tratar erro e orientar a desativar sua disponibilidade.

### 4. Coleções

Listar nome, slug, descrição e situação ativa. Criar/editar com esses mesmos campos; excluir com confirmação.

- Rotas: `GET/POST /api/collections`, `GET/PUT/DELETE /api/collections/{id}`.
- Nome obrigatório. Uma coleção usada por produtos pode não ser excluível por restrição do banco.
- A resposta de exclusão possui atualmente a propriedade `nessage` (erro de digitação); não depender dela para confirmar sucesso.

### 5. Categorias

Listar nome, descrição e situação ativa. Criar/editar/excluir com confirmação.

- Rotas: `GET/POST /api/categories`, `GET/PUT/DELETE /api/categories/{id}`.
- Nome obrigatório. Categoria associada a produto pode não ser excluível por restrição do banco.

### 6. Canais de venda

Listar nome, descrição e situação ativa. Criar/editar/excluir com confirmação.

- Rotas: `GET/POST /api/saleschannels`, `GET/GET por ID/PUT/DELETE /api/saleschannels/{id}`.
- Nome obrigatório. Venda existente pode impedir exclusão do canal. Usar canais ativos na seleção de nova venda.

## Fluxos principais

1. **Preparar catálogo:** cadastrar categorias, coleções e canais; depois cadastrar produtos com categoria/coleção, preço e estoque.
2. **Registrar venda:** selecionar canal ativo, incluir produtos disponíveis, conferir estoque e descontos e salvar. A API cria a venda e os itens juntos.
3. **Cancelar venda:** confirmar o cancelamento no detalhe; a API marca como cancelada e devolve quantidades ao estoque.
4. **Acompanhar resultado:** consultar resumo com período e abrir a lista de vendas para investigar os registros.

## Requisitos gerais de interface

- Estados de carregamento, lista vazia, erro de conexão, não encontrado e sucesso.
- Confirmação antes de excluir cadastros e cancelar venda.
- Mensagens legíveis para erros `400` (dados inválidos), `404` (registro ausente), `409` (conflito de estoque/status) e erros de persistência.
- Valores monetários em reais; datas apresentadas no fuso de São Paulo. Enviar datas em ISO 8601 com offset.
- Recarregar dados de produto após venda/cancelamento para refletir o estoque atualizado.
- Não há filtros ou paginação nas listas de produtos, coleções, categorias e canais; a tela deve comportar listas completas.

## Limitações e alinhamentos recomendados na API

Estes pontos afetam diretamente a implementação do frontend e devem ser alinhados antes de fechar os contratos:

1. `GET /api/products` e `GET /api/products/{id}` não retornam `CategoryId`, embora o `PUT` exija esse ID. A leitura individual também não retorna `Slug` da coleção nem categoria; incluir IDs/nomes relacionados no DTO facilitaria o formulário.
2. `POST /api/products` espera `CollectionId` e `CategoryId`; valida a categoria, mas não verifica a coleção. Uma coleção inexistente pode resultar em erro de banco.
3. A tela de produto precisa de nomes relacionados, mas hoje os DTOs de produto retornam IDs, enquanto as listas auxiliares podem fornecer o mapeamento.
4. Os endpoints de criar/editar/excluir item de venda existem no código, mas não estão registrados no `Program.cs`. O fluxo disponível e consistente é criar itens dentro de `POST /api/sales`; a API registrada não oferece manutenção individual dos itens.
5. A exclusão de coleção devolve `nessage`; padronizar para `message`. Também há uma rota de atualização de coleção registrada como `api/collections/{id}` sem barra inicial; validar o endereço efetivo e padronizá-lo.
6. Algumas exclusões retornam erro de banco genérico quando há relacionamentos; seria melhor retornar `409 Conflict` com mensagem que indique o vínculo impeditivo.
7. Não há autenticação/autorização nem contrato OpenAPI encontrado. Antes de expor o painel fora do ambiente local, definir autenticação e publicar documentação da API.

## Fora do escopo suportado hoje

Login e gestão de usuários, permissões, upload de imagens, busca/filtros de catálogo no servidor, CRUD de itens de venda independente, relatórios exportáveis e integrações com marketplaces não aparecem implementados no backend atual.

## Inventário de campos por processo

Esta seção detalha os campos que devem aparecer no protótipo e a relação deles com os contratos atuais. IDs são valores técnicos: o protótipo deve mostrar nomes legíveis em seletores, mantendo o ID associado internamente.

### Processo: cadastrar e manter produto

| Campo no protótipo | Campo da API | Tipo / apresentação | Quando aparece e comportamento |
|---|---|---|---|
| Nome | `Name` | Texto | Obrigatório; precisa conter algum caractere além de espaços. |
| Descrição | `Description` | Texto longo | Opcional para uso; enviada no cadastro e edição. |
| Altura | `Height` | Número decimal, unidade a definir (ex.: cm) | Obrigatória e maior que zero. |
| Largura | `Width` | Número decimal, mesma unidade da altura | Obrigatória e maior que zero. |
| Peso | `Weight` | Número decimal, unidade a definir (ex.: g) | Obrigatório e maior que zero. |
| Preço | `Price` | Moeda (R$) | Obrigatório e maior que zero; aparece também como preço atual nas vendas. |
| Disponível para venda | `IsAvailable` | Ativo/inativo | Controla se a API aceita o produto em uma nova venda. |
| Coleção | `CollectionId` | Seletor por nome | Obrigatório no contrato; a API não verifica explicitamente se o ID existe antes de salvar. |
| Categoria | `CategoryId` | Seletor por nome | Obrigatório; a API valida que a categoria exista. |
| Estoque inicial | `StockQuantity` | Inteiro | Apenas criação; opcional no JSON e assume zero. Não faz parte do `PUT` de produto. |
| Estoque atual | `StockQuantity` | Inteiro, somente leitura na ficha | Alterar em ação/modal separado via `PATCH /api/products/{id}/stock`; não negativo. |
| Identificador | `Id` | UUID, oculto | Gerado pelo backend e usado para abrir/editar/excluir. |

Na lista, planejar colunas nome, categoria, coleção, preço, disponibilidade e estoque. Os DTOs atuais de produto não trazem `CategoryId` nem os nomes relacionados; para protótipo, esses rótulos podem ser resolvidos cruzando os IDs de produto com `GET /api/categories` e `GET /api/collections`. A resposta individual inclui `CollectionId`, mas não `CategoryId`, o que limita preencher a edição com segurança até o contrato ser corrigido.

### Processo: manter coleção

| Campo no protótipo | Campo da API | Tipo / apresentação | Comportamento |
|---|---|---|---|
| Nome | `Name` | Texto | Obrigatório. |
| Slug | `Slug` | Texto curto / identificador URL | Capturado no cadastro e edição; pode ser sugerido a partir do nome, mas confirmar com o usuário. |
| Descrição | `Description` | Texto longo | Opcional. |
| Ativa | `IsActive` | Ativo/inativo | Usar para indicar se a coleção está em uso; API não filtra produtos por esse campo. |
| Identificador | `Id` | UUID, oculto | Gerado pelo backend. |

A listagem retorna todos esses campos. A consulta por ID retorna atualmente `Id`, `Name`, `Description` e `IsActive`, sem `Slug`; prefira carregar o registro da listagem ou alinhar o DTO antes de depender da tela de edição isolada.

### Processo: manter categoria

| Campo no protótipo | Campo da API | Tipo / apresentação | Comportamento |
|---|---|---|---|
| Nome | `Name` | Texto | Obrigatório. |
| Descrição | `Description` | Texto longo | Opcional. |
| Ativa | `IsActive` | Ativo/inativo | Campo administrativo; a API não usa esse status para bloquear seleção de categoria em produto. |
| Identificador | `Id` | UUID, oculto | Gerado pelo backend. |

### Processo: manter canal de venda

| Campo no protótipo | Campo da API | Tipo / apresentação | Comportamento |
|---|---|---|---|
| Nome | `Name` | Texto | Obrigatório. |
| Descrição | `Description` | Texto longo | Opcional e anulável. |
| Ativo | `IsActive` | Ativo/inativo | Usar apenas canais ativos no seletor de nova venda. A API de criação de venda verifica existência, mas não verifica se está ativo. |
| Identificador | `Id` | UUID, oculto | Gerado pelo backend. |

### Processo: registrar venda

#### Cabeçalho

| Campo no protótipo | Campo da API | Origem | Regras / apresentação |
|---|---|---|---|
| Canal de venda | `SalesChannelId` | Seletor de `GET /api/saleschannels` | Obrigatório; mostrar nome, enviar UUID. Priorizar canais ativos. |
| Data e hora | `SaleDate` | Entrada de data/hora | Obrigatória; enviar ISO 8601 com offset de São Paulo. |
| Desconto da venda | `DiscountAmount` | Entrada monetária | Zero ou positivo, no máximo duas casas decimais e não pode exceder o subtotal dos itens. |
| Observações | `Notes` | Texto longo | Opcional; máximo 750 caracteres. |

#### Itens da venda (uma ou mais linhas)

| Campo no protótipo | Campo enviado | Origem / cálculo | Regras / apresentação |
|---|---|---|---|
| Produto | `ProductId` | Seletor de produtos | Enviar UUID. Exibir apenas disponíveis; mostrar preço e estoque para decisão. |
| Quantidade | `Quantity` | Entrada inteira | Maior que zero; avisar se exceder estoque conhecido. O servidor confirma estoque ao salvar. |
| Preço unitário | Não enviado no `POST /api/sales` | `Price` atual do produto | Somente leitura no protótipo. A API define o preço no momento da venda. |
| Desconto do item | `Items[].DiscountAmount` | Entrada monetária | Zero ou positivo, no máximo duas casas e limitado ao preço unitário × quantidade. |
| Total bruto do item | Derivado | `preço × quantidade` | Exibição de apoio. |
| Total líquido do item | Resposta `Items[].TotalAmount` | Calculado pelo servidor | `preço × quantidade − desconto do item`, arredondado para centavos. |

#### Totais e retorno

| Campo | Campo da API | Uso no protótipo |
|---|---|---|
| Subtotal | `Subtotal` | Calculado pelo servidor como soma dos totais líquidos dos itens (já descontados os descontos por item). Somente leitura. |
| Desconto da venda | `DiscountAmount` | Desconto adicional no cabeçalho. Não confundir com soma dos descontos dos itens. |
| Total da venda | `TotalAmount` | Calculado pelo servidor: subtotal menos desconto geral. Somente leitura. |
| Situação | `Status` | Retorno textual `Completed` ou `Cancelled`; exibir como “Concluída” ou “Cancelada”. Nova venda nasce concluída. |
| Itens retornados | `Items` | Cada item contém `Id`, `ProductId`, `ProductName`, `Quantity`, `UnitPrice`, `DiscountAmount` e `TotalAmount`. |
| Identificador da venda | `Id` | UUID gerado pelo backend; usar para detalhe e cancelamento. |

Importante para a hierarquia visual: o desconto de cada linha já reduz o subtotal; `DiscountAmount` do cabeçalho é um desconto extra. Para explicar o total, o protótipo pode mostrar “descontos nos itens” (soma de `Items[].DiscountAmount`), “desconto da venda” e o total final em linhas separadas.

### Processo: consultar, filtrar e paginar vendas

| Controle/coluna | Campo ou parâmetro | Observação |
|---|---|---|
| Data inicial | `startDate` | Filtro inclusivo por dia no fuso de São Paulo, formato `AAAA-MM-DD`. |
| Data final | `endDate` | Filtro inclusivo por dia; início posterior ao fim é inválido. |
| Canal | `salesChannelId` | Filtro opcional por UUID. |
| Situação | `status` | Filtro opcional: `Completed` ou `Cancelled`. |
| Página | `page` | Inteiro a partir de 1; padrão 1. |
| Itens por página | `pageSize` | Padrão 20; intervalo permitido de 1 a 100. |
| Colunas da lista | `SaleDate`, `SalesChannelName`, `Status`, `Subtotal`, `DiscountAmount`, `TotalAmount` | Também há `Id`, `SalesChannelId` e `Notes`; não há itens na resposta de lista. |
| Metadados de paginação | `Page`, `PageSize`, `TotalCount` | Usar para navegação e contagem de resultados; `Items` contém a página atual. |

### Processo: consultar resumo de vendas

| Dado exibido | Campo da API | Visual recomendado |
|---|---|---|
| Período aplicado | `StartDate`, `EndDate` | Mostrar junto aos filtros. |
| Número de vendas | `SaleCount` | Cartão de indicador. |
| Descontos totais | `DiscountAmount` | Cartão em moeda. Inclui descontos gerais e descontos dos itens. |
| Faturamento total | `TotalAmount` | Cartão em moeda. |
| Quebra por canal | `ByChannel[]` | `SalesChannelId`, `SalesChannelName`, `SaleCount`, `DiscountAmount`, `TotalAmount`; tabela ou gráfico. |
| Quebra por dia | `ByDay[]` | `Date`, `SaleCount`, `DiscountAmount`, `TotalAmount`; gráfico temporal. |

Resumo considera somente vendas concluídas. Diferente da listagem de vendas, o endpoint de resumo não oferece filtro de canal nem paginação.

### Processo: editar venda concluída

Campos editáveis no `PUT /api/sales/{id}`: canal (`SalesChannelId`), data/hora (`SaleDate`), desconto geral (`DiscountAmount`) e observações (`Notes`). O servidor recalcula o subtotal com base nos itens existentes e recalcula o total. Venda cancelada não pode ser alterada. Como não existe rota registrada para atualizar itens no momento, não desenhar edição de produto, quantidade ou desconto por item como parte deste fluxo sem ajuste prévio da API.

### Processo: cancelar venda

Não há formulário adicional. A ação usa o `Id` da venda e pede confirmação contextual (data, canal e total). O backend troca `Status` para cancelada e repõe no estoque as quantidades de todos os itens. Em caso de repetição, apresentar o conflito como “Esta venda já está cancelada”.

### Processo: ajustar estoque

| Campo | Campo da API | Comportamento |
|---|---|---|
| Produto | `{id}` da rota | Identificado pela ficha/lista; não vai no corpo. |
| Nova quantidade | `StockQuantity` | Inteiro não negativo enviado em `PATCH /api/products/{id}/stock`. É o novo saldo absoluto, não uma quantidade de entrada/saída. |

Para um protótipo operacionalmente ideal, deixar explícito que o campo substitui o saldo atual. O backend ainda não oferece histórico de movimentações, motivo, ajuste incremental ou auditoria de estoque.

### Resumo de dados que devem ser calculados no protótipo

- Cadastro de produto: nenhuma soma; respeitar unidades consistentes para dimensões e peso (as unidades ainda precisam ser decididas pelo produto/negócio).
- Linha de venda: `total líquido = preço unitário × quantidade − desconto do item`.
- Venda: `subtotal = soma dos totais líquidos das linhas`; `total = subtotal − desconto geral`.
- Indicador de desconto total: `desconto geral + soma dos descontos por item` quando a intenção for informar o desconto concedido em toda a venda.
- O servidor é a fonte final dos valores e deve ser tratado como autoritativo após salvar.

## Autenticação do painel

O painel deve iniciar numa tela de login com usuário e senha. Enviar `POST /api/auth/login` com `{ username, password }`; em sucesso, guardar `accessToken` e sua `expiresAt` em armazenamento protegido e enviar `Authorization: Bearer <accessToken>` nas chamadas seguintes. Tratar `401` como credenciais inválidas ou sessão expirada, limpar o token local e voltar ao login. A API não oferece refresh token ou logout com revogação; a sessão termina quando o token expira (padrão de 60 minutos).

O primeiro usuário é criado uma única vez por `POST /api/auth/register`, com `{ username, password, bootstrapKey }`. Esse é um fluxo de configuração inicial, não cadastro público: o segredo temporário `bootstrapKey` precisa ser fornecido pelo responsável pela instalação e removido da configuração do servidor após criar a conta. O formulário de login comum não deve exibir esse campo. A API exige senha de 12 a 128 caracteres, limita login/cadastro a 10 requisições por minuto por IP e exige autenticação em todas as rotas de negócio.
