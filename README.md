FlexTime – API de Controle de Registros de Trabalho

API REST desenvolvida em .NET 8, utilizando uma arquitetura organizada em Domain, Application, Infrastructure e API, seguindo princípios de Clean Architecture.
Permite gerenciar registros de entrada/saída de usuários, com suporte a CRUD completo, Swagger e persistência via Entity Framework Core.

🚀 Funcionalidades

✔ Criar registro de trabalho
✔ Listar todos os registros
✔ Buscar registro por ID
✔ Atualizar registro
✔ Excluir registro
✔ Documentação Swagger
✔ Estrutura limpa e escalável
✔ Uso de DTOs, Services, Repositories e EF Core

🏗 Arquitetura do Projeto

Estrutura em quatro camadas:

FlexTimeSolution/
│
├── FlexTime.API              → Controllers, Configurações, Endpoints
├── FlexTime.Application      → DTOs, Interfaces, Services
├── FlexTime.Domain           → Entidades, Enums, Interfaces de Repositório
└── FlexTime.Infrastructure   → DbContext, Repositórios, EF Core

🔹 Domain

Contém as regras centrais do sistema.

Entities/WorkRecord.cs

Enums/WorkRecordMode.cs

Repositories/IWorkRecordRepository.cs

🔹 Application

Regras de aplicação + DTOs + Services

DTOs/WorkRecordDto.cs

Interfaces/IWorkRecordService.cs

Services/WorkRecordServiceImpl.cs

🔹 Infrastructure

Implementações concretas

Data/AppDbContext.cs

Repositories/WorkRecordRepository.cs

🔹 API

Camada de apresentação com Controllers

Controllers/WorkRecordController.cs

🛠 Tecnologias Utilizadas

.NET 8

C#

Entity Framework Core

SQLite

Swagger/OpenAPI

Dependency Injection

LINQ

Async/Await

⚙️ Como Executar o Projeto
1. Clonar o repositório
git clone https://github.com/seu-repo/flextime.git
cd flextime

2. Restaurar dependências
dotnet restore

3. Rodar o build
dotnet build

4. Rodar a API

Dentro da pasta do projeto FlexTime.API:

cd FlexTime.API
dotnet run

🌐 URL da API

A API roda automaticamente em:

🔵 https://localhost:5001

🟢 http://localhost:5000

📄 Documentação Swagger

Após rodar a API, acesse:

👉 https://localhost:5001/swagger/index.html

Aqui você encontra todos os endpoints disponíveis.

🔌 Endpoints Disponíveis
✔ GET /api/WorkRecord

Lista todos os registros.

✔ GET /api/WorkRecord/{id}

Busca registro pelo ID.

✔ POST /api/WorkRecord

Cria um novo registro.

Exemplo JSON:

{
  "userId": "usuario123",
  "date": "2025-01-21T09:00:00",
  "mode": 0,
  "notes": "Início de expediente"
}

✔ PUT /api/WorkRecord/{id}

Atualiza registro existente.

✔ DELETE /api/WorkRecord/{id}

Remove o registro.

🧩 Modelo de Dados
WorkRecord
{
  "id": "guid",
  "userId": "string",
  "date": "2025-01-21T00:00:00",
  "mode": "Entry/Exit",
  "notes": "string"
}

🔒 Enum: WorkRecordMode
public enum WorkRecordMode
{
    Entry = 0,
    Exit = 1
}

🏅 Qualidade e Boas Práticas

Esta API segue boas práticas como:

✔ Arquitetura Clean
✔ Separação clara entre camadas
✔ DTOs e entidades bem definidas
✔ Repository + Service Pattern
✔ Código limpo e organizado
✔ Swagger configurado
✔ Async/Await em todas as operações

📌 Conclusão

A FlexTime API é um projeto robusto, bem estruturado e pronto para uso acadêmico ou profissional.
Sua arquitetura modular facilita manutenção, escalabilidade e futuras expansões.