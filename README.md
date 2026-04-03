# 🏗️ Achô! — Backend API

Backend do marketplace local **Achô!**, construído com **.NET 8** seguindo os princípios de **Clean Architecture**.

Este projeto serve como API para o aplicativo mobile [Achô!](https://github.com/hdldev123/app-ach-), que conecta consumidores a comércios de bairro como padarias, mercados, farmácias e restaurantes.

---

## 🛠️ Stack

| Tecnologia | Uso |
|---|---|
| **.NET 8** | Plataforma base |
| **ASP.NET Core Web API** | Camada de apresentação (REST) |
| **Entity Framework Core 8** | ORM / acesso a dados |
| **PostgreSQL (Supabase)** | Banco de dados relacional |
| **Firebase Authentication** | Autenticação de usuários (gerenciada no frontend) |
| **JWT Bearer** | Validação de tokens Firebase na API |
| **Swagger / Swashbuckle** | Documentação interativa da API |
| **Clean Architecture** | Padrão arquitetural |

---

## 📐 Arquitetura

O projeto segue **Clean Architecture (N-Tier)**, separando responsabilidades em 4 camadas com regra de dependência de fora para dentro:

```
┌──────────────────────────────────────────────┐
│                  Acho.Api                    │  ← ASP.NET Core Web API
│            (Controllers, Program.cs)         │
├──────────────────────────────────────────────┤
│             Acho.Infrastructure              │  ← EF Core, Repositórios
│          (DbContext, Data Access)            │
├──────────────────────────────────────────────┤
│              Acho.Application                │  ← Interfaces, Serviços
│        (Use Cases, Contracts, DTOs)          │
├──────────────────────────────────────────────┤
│                Acho.Domain                   │  ← Entidades, Enums
│          (Regras de Negócio Puras)           │
└──────────────────────────────────────────────┘
```

### Referências entre projetos

| Projeto | Tipo | Referencia |
|---|---|---|
| `Acho.Domain` | Class Library | Nenhuma (camada mais interna) |
| `Acho.Application` | Class Library | → `Acho.Domain` |
| `Acho.Infrastructure` | Class Library | → `Acho.Domain` + `Acho.Application` |
| `Acho.Api` | ASP.NET Core Web API | → `Acho.Application` + `Acho.Infrastructure` |

---

## 📂 Estrutura do Projeto

```
Acho.Backend/
├── Acho.Backend.slnx                                # Solution (formato XML)
│
├── src/
│   ├── Acho.Domain/                                  # 🟢 Camada de Domínio
│   │   ├── Acho.Domain.csproj
│   │   ├── Entities/
│   │   │   ├── Usuario.cs
│   │   │   ├── Loja.cs
│   │   │   ├── Produto.cs
│   │   │   ├── Pedido.cs
│   │   │   └── ItemPedido.cs
│   │   └── Enums/
│   │       ├── StatusPedido.cs
│   │       ├── CategoriaLoja.cs
│   │       └── FormaPagamento.cs
│   │
│   ├── Acho.Application/                             # 🔵 Camada de Aplicação
│   │   ├── Acho.Application.csproj
│   │   ├── DependencyInjection.cs
│   │   └── Interfaces/
│   │       ├── ILojaRepository.cs
│   │       ├── IProdutoRepository.cs
│   │       ├── IPedidoRepository.cs
│   │       └── IUsuarioRepository.cs
│   │
│   ├── Acho.Infrastructure/                          # 🟠 Camada de Infraestrutura
│   │   ├── Acho.Infrastructure.csproj
│   │   ├── DependencyInjection.cs
│   │   └── Data/
│   │       └── ApplicationDbContext.cs
│   │
│   └── Acho.Api/                                     # 🔴 Camada de Apresentação
│       ├── Acho.Api.csproj
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── Properties/
│           └── launchSettings.json
│
└── README.md
```

---

## 🟢 Acho.Domain — Camada de Domínio

Contém as **entidades de negócio** e **enumerações**. Sem nenhuma dependência externa.

### Entidades

#### `Usuario`

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Id` | `Guid` | Identificador único (PK interna) |
| `FirebaseUid` | `string` | UID do Firebase Authentication (único, indexado) |
| `Nome` | `string` | Nome completo |
| `Email` | `string` | E-mail (único, indexado) |
| `Telefone` | `string` | Telefone de contato |
| `Endereco` | `string` | Endereço completo |
| `Bairro` | `string` | Bairro |
| `Cidade` | `string` | Cidade |
| `Ativo` | `bool` | Se o usuário está ativo (default: `true`) |
| `DataCriacao` | `DateTime` | Data de criação (UTC) |
| `DataAtualizacao` | `DateTime?` | Última atualização |
| **Navegação** | `ICollection<Pedido>` | Pedidos do usuário |

> **Nota:** A autenticação (criação de conta e login) é gerenciada pelo **Firebase Authentication** no frontend. A API recebe o token JWT do Firebase no cabeçalho `Authorization` e o valida via middleware. A propriedade `FirebaseUid` armazena o UID do usuário no Firebase, permitindo vincular o token validado ao registro interno do banco de dados.

#### `Loja`

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Id` | `Guid` | Identificador único |
| `Nome` | `string` | Nome da loja |
| `Descricao` | `string` | Descrição da loja |
| `Categoria` | `CategoriaLoja` | Categoria (enum) |
| `ImagemUrl` | `string` | URL da imagem |
| `Endereco` | `string` | Endereço da loja |
| `Bairro` | `string` | Bairro |
| `Cidade` | `string` | Cidade |
| `Telefone` | `string` | Telefone de contato |
| `HorarioAbertura` | `string` | Horário de abertura |
| `HorarioFechamento` | `string` | Horário de fechamento |
| `Avaliacao` | `double` | Nota média de avaliação |
| `TempoEntregaMinutos` | `int` | Tempo estimado de entrega |
| `TaxaEntrega` | `decimal` | Valor da taxa de entrega |
| `Ativa` | `bool` | Se a loja está ativa (default: `true`) |
| `DataCriacao` | `DateTime` | Data de criação (UTC) |
| `DataAtualizacao` | `DateTime?` | Última atualização |
| **Navegação** | `ICollection<Produto>` | Produtos da loja |
| **Navegação** | `ICollection<Pedido>` | Pedidos recebidos |

#### `Produto`

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Id` | `Guid` | Identificador único |
| `LojaId` | `Guid` | FK → Loja |
| `Nome` | `string` | Nome do produto |
| `Descricao` | `string` | Descrição |
| `Preco` | `decimal` | Preço unitário |
| `ImagemUrl` | `string` | URL da imagem |
| `Categoria` | `string` | Categoria do produto |
| `Disponivel` | `bool` | Se está disponível (default: `true`) |
| `DataCriacao` | `DateTime` | Data de criação (UTC) |
| `DataAtualizacao` | `DateTime?` | Última atualização |
| **Navegação** | `Loja` | Loja proprietária |

#### `Pedido`

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Id` | `Guid` | Identificador único |
| `UsuarioId` | `Guid` | FK → Usuario |
| `LojaId` | `Guid` | FK → Loja |
| `Status` | `StatusPedido` | Status atual (enum, default: `Pendente`) |
| `SubTotal` | `decimal` | Soma dos itens |
| `TaxaEntrega` | `decimal` | Taxa de entrega |
| `ValorTotal` | `decimal` | Valor total (subtotal + taxa) |
| `EnderecoEntrega` | `string` | Endereço de entrega |
| `FormaPagamento` | `FormaPagamento` | Forma de pagamento (enum) |
| `Observacao` | `string?` | Observações opcionais |
| `DataCriacao` | `DateTime` | Data de criação (UTC) |
| `DataAtualizacao` | `DateTime?` | Última atualização |
| **Navegação** | `Usuario` | Usuário que fez o pedido |
| **Navegação** | `Loja` | Loja do pedido |
| **Navegação** | `ICollection<ItemPedido>` | Itens do pedido |

#### `ItemPedido`

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Id` | `Guid` | Identificador único |
| `PedidoId` | `Guid` | FK → Pedido |
| `ProdutoId` | `Guid` | FK → Produto |
| `NomeProduto` | `string` | Nome do produto (snapshot) |
| `Quantidade` | `int` | Quantidade |
| `PrecoUnitario` | `decimal` | Preço unitário (snapshot) |
| `Subtotal` | `decimal` | Propriedade calculada (`Quantidade × PrecoUnitario`) |
| `Observacao` | `string?` | Observações do item |
| **Navegação** | `Pedido` | Pedido pai |
| **Navegação** | `Produto` | Produto referenciado |

### Enumerações

#### `StatusPedido`

| Valor | Nome | Descrição |
|---|---|---|
| 0 | `Pendente` | Pedido criado, aguardando confirmação |
| 1 | `Confirmado` | Pedido aceito pela loja |
| 2 | `EmPreparo` | Pedido sendo preparado |
| 3 | `SaiuParaEntrega` | Pedido saiu para entrega |
| 4 | `Entregue` | Pedido entregue ao cliente |
| 5 | `Cancelado` | Pedido cancelado |

#### `CategoriaLoja`

| Valor | Nome |
|---|---|
| 0 | `Padaria` |
| 1 | `Mercado` |
| 2 | `Farmacia` |
| 3 | `Restaurante` |
| 4 | `Acougue` |
| 5 | `Hortifruti` |
| 6 | `Petshop` |
| 7 | `Outros` |

#### `FormaPagamento`

| Valor | Nome |
|---|---|
| 0 | `Dinheiro` |
| 1 | `CartaoCredito` |
| 2 | `CartaoDebito` |
| 3 | `Pix` |

---

## 🔵 Acho.Application — Camada de Aplicação

Define os **contratos (interfaces)** dos repositórios e o ponto de extensão para **injeção de dependência**.

### Interfaces de Repositório

#### `IUsuarioRepository`

```csharp
Task<Usuario?> ObterPorIdAsync(Guid id);
Task<Usuario?> ObterPorFirebaseUidAsync(string firebaseUid);
Task<Usuario?> ObterPorEmailAsync(string email);
Task AdicionarAsync(Usuario usuario);
Task AtualizarAsync(Usuario usuario);
```

#### `ILojaRepository`

```csharp
Task<IEnumerable<Loja>> ObterTodasAsync();
Task<Loja?> ObterPorIdAsync(Guid id);
Task<IEnumerable<Loja>> ObterPorCategoriaAsync(int categoria);
Task<IEnumerable<Loja>> BuscarPorNomeAsync(string nome);
Task AdicionarAsync(Loja loja);
Task AtualizarAsync(Loja loja);
Task RemoverAsync(Guid id);
```

#### `IProdutoRepository`

```csharp
Task<IEnumerable<Produto>> ObterPorLojaAsync(Guid lojaId);
Task<Produto?> ObterPorIdAsync(Guid id);
Task AdicionarAsync(Produto produto);
Task AtualizarAsync(Produto produto);
Task RemoverAsync(Guid id);
```

#### `IPedidoRepository`

```csharp
Task<IEnumerable<Pedido>> ObterPorUsuarioAsync(Guid usuarioId);
Task<Pedido?> ObterPorIdAsync(Guid id);
Task AdicionarAsync(Pedido pedido);
Task AtualizarStatusAsync(Guid id, int status);
```

### Injeção de Dependência

O método `AddApplication()` registra os serviços da camada de aplicação:

```csharp
builder.Services.AddApplication();
```

---

## 🟠 Acho.Infrastructure — Camada de Infraestrutura

Implementa o **acesso a dados** com Entity Framework Core e SQL Server.

### `ApplicationDbContext`

Herda de `DbContext` e expõe os seguintes `DbSet`:

| DbSet | Entidade |
|---|---|
| `Usuarios` | `Usuario` |
| `Lojas` | `Loja` |
| `Produtos` | `Produto` |
| `Pedidos` | `Pedido` |
| `ItensPedido` | `ItemPedido` |

#### Configurações via Fluent API

- **Usuario**: `FirebaseUid` e `Email` com índices únicos, campos obrigatórios com tamanhos máximos definidos
- **Loja**: Relacionamento 1:N com `Produto` (cascade delete) e 1:N com `Pedido`
- **Produto**: Preço como `decimal(10,2)`, campo obrigatório
- **Pedido**: FK para `Usuario` e `Loja` com `DeleteBehavior.Restrict`, cascade delete nos `Itens`
- **ItemPedido**: `Subtotal` ignorado pelo EF (propriedade calculada), FK para `Produto` com `Restrict`

### Pacotes NuGet

| Pacote | Versão |
|---|---|
| `Microsoft.EntityFrameworkCore` | 8.0.11 |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 8.0.11 |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.11 |

### Injeção de Dependência

O método `AddInfrastructure(IConfiguration)` registra o `ApplicationDbContext` com SQL Server:

```csharp
builder.Services.AddInfrastructure(builder.Configuration);
```

---

## 🔴 Acho.Api — Camada de Apresentação

Projeto **ASP.NET Core Web API** que serve como ponto de entrada da aplicação.

### `Program.cs`

- Registra `Controllers`, `EndpointsApiExplorer` e `SwaggerGen`
- Configura **autenticação JWT** para validar tokens do Firebase Authentication
- Chama `AddApplication()` e `AddInfrastructure()` para registrar as camadas
- Configura Swagger UI em ambiente de desenvolvimento
- Pipeline: `UseHttpsRedirection()` → `UseAuthentication()` → `UseAuthorization()`

### Autenticação (Firebase JWT)

A API valida tokens JWT emitidos pelo **Firebase Authentication**. O frontend se autentica com o Firebase e envia o token no cabeçalho:

```
Authorization: Bearer <firebase_id_token>
```

Configuração no `appsettings.json`:

```json
{
  "Firebase": {
    "ProjectId": "SEU_FIREBASE_PROJECT_ID"
  }
}
```

| Parâmetro | Valor |
|---|---|
| Authority | `https://securetoken.google.com/{ProjectId}` |
| ValidIssuer | `https://securetoken.google.com/{ProjectId}` |
| ValidAudience | `{ProjectId}` |

### Configuração do Swagger

- **Título**: Achô! API
- **Versão**: v1
- **Endpoint**: `/swagger/v1/swagger.json`
- **UI**: Disponível em `/swagger` (apenas em Development)

### Connection Strings

| Ambiente | Banco | Connection String |
|---|---|---|
| Produção | PostgreSQL (Supabase) | `Host=SEU_HOST_SUPABASE.supabase.co;Database=postgres;Username=postgres;Password=SUA_SENHA;SSL Mode=Require;Trust Server Certificate=true;` |
| Development | PostgreSQL (Supabase) | `Host=SEU_HOST_SUPABASE.supabase.co;Database=postgres;Username=postgres;Password=SUA_SENHA;SSL Mode=Require;Trust Server Certificate=true;` |

### URLs da API

| Perfil | URL |
|---|---|
| HTTP | `http://localhost:5000` |
| HTTPS | `https://localhost:5001` |

---

## 🚀 Como Iniciar

### Pré-requisitos

- **.NET 8 SDK** ou superior
- **PostgreSQL** (via Supabase ou local)
- **Projeto Firebase** com Authentication habilitado

### Setup

```bash
# 1. Restaurar dependências
dotnet restore

# 2. Configurar o Firebase Project ID em appsettings.Development.json
#    Substitua "SEU_FIREBASE_PROJECT_ID" pelo ID do seu projeto Firebase

# 3. Configurar a connection string do Supabase em appsettings.Development.json
#    Substitua "SEU_HOST_SUPABASE.supabase.co" e "SUA_SENHA" pelas credenciais do Supabase

# 4. Ajustar a connection string em appsettings.Development.json (se necessário)

# 5. Criar o banco de dados via migrations
dotnet ef migrations add InitialCreate --project src/Acho.Infrastructure --startup-project src/Acho.Api
dotenv ef database update --project src/Acho.Infrastructure --startup-project src/Acho.Api

# 6. Executar a API
dotnet run --project src/Acho.Api
```

Acesse o Swagger em: `https://localhost:5001/swagger`

---

## 🗺️ Diagrama de Relacionamentos

```
Usuario (1) ──────────── (*) Pedido
                              │
Loja (1) ─────────────── (*) Pedido
  │                           │
  └── (*) Produto        (*) ItemPedido (*) ── (1) Produto
```

| Relacionamento | Tipo | Delete Behavior |
|---|---|---|
| Loja → Produtos | 1:N | Cascade |
| Loja → Pedidos | 1:N | Restrict |
| Usuario → Pedidos | 1:N | Restrict |
| Pedido → ItensPedido | 1:N | Cascade |
| ItemPedido → Produto | N:1 | Restrict |

---

## 🔮 Próximos Passos

- [ ] Configurar a chave do projeto Firebase no `appsettings.json` para validação do JWT
- [ ] Implementar os repositórios concretos na camada Infrastructure
- [ ] Criar Controllers na camada Api (Lojas, Produtos, Pedidos, Usuarios)
- [ ] Adicionar DTOs e mapeamento (AutoMapper ou Mapster)
- [ ] Adicionar validações (FluentValidation)
- [ ] Implementar padrão CQRS com MediatR (opcional)
- [ ] Configurar migrations do EF Core
- [ ] Adicionar testes unitários e de integração
- [ ] Configurar CI/CD
- [ ] Integrar com o app mobile React Native

---

## 📄 Licença

MIT
