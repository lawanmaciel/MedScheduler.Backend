# MedScheduler Backend

Sistema de agendamento médico desenvolvido em .NET 9 com arquitetura limpa e PostgreSQL.

## 📋 Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/)

## 🚀 Instruções para Executar

### 1. Configuração do Banco de Dados

1. Instale o PostgreSQL
2. Crie um banco de dados chamado `MedScheduler`:
```sql
CREATE DATABASE "MedScheduler";
```

3. Configure a string de conexão no arquivo `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "MedSchedulerContext": "Host=localhost;Database=MedScheduler;Port=5432;Username=postgres;Password=postgres"
  }
}
```

### 2. Executar o Projeto

1. Clone o repositório e navegue até a pasta do backend:
```bash
cd MedScheduler.Backend
```

2. Restaure as dependências:
```bash
dotnet restore
```

3. Execute as migrações do banco de dados:
```bash
cd MedScheduler.Api
dotnet ef database update
```

4. Execute o projeto:
```bash
dotnet run --project MedScheduler.Api
```

O servidor estará disponível em: `https://localhost:5000` ou `http://localhost:5000`

## 🏗️ Arquitetura do Projeto

O projeto segue os princípios da **Clean Architecture** com as seguintes camadas:

### 📁 Estrutura de Pastas

```
MedScheduler.Backend/
├── MedScheduler.Api/           # Camada de Apresentação (Controllers/Endpoints)
├── MedScheduler.Application/   # Camada de Aplicação (Services/Contracts)
├── MedScheduler.Domain/        # Camada de Domínio (Entities/Enums)
├── MedScheduler.Infra/         # Camada de Infraestrutura (Data/Repositories)
└── MedScheduler.Shareable/     # Camada Compartilhada (Utilities)
```

### 🔧 Tecnologias Utilizadas

- **.NET 9.0** - Framework principal
- **Entity Framework Core 9.0** - ORM para acesso a dados
- **PostgreSQL** - Banco de dados relacional
- **JWT Bearer** - Autenticação e autorização
- **Swagger/OpenAPI** - Documentação da API
- **Minimal APIs** - Endpoints da API
- **FluentValidation** - Validação de dados
- **Structured Logging** - Logging estruturado
- **API Versioning** - Versionamento de API
- **Custom Exceptions** - Exceptions específicas do domínio
- **Value Objects** - Objetos de valor para validação
- **Pagination** - Paginação de resultados

## 🗄️ Configuração do Banco de Dados

### String de Conexão

```json
{
  "ConnectionStrings": {
    "MedSchedulerContext": "Host=localhost;Database=MedScheduler;Port=5432;Username=postgres;Password=postgres"
  }
}
```

### Entidades Principais

- **User** - Usuários do sistema (médicos e pacientes)
- **Doctor** - Informações específicas dos médicos
- **Patient** - Informações específicas dos pacientes
- **DoctorSchedule** - Horários disponíveis dos médicos
- **PatientSchedule** - Agendamentos dos pacientes

### Value Objects

- **Email** - Validação e formatação de emails
- **Crm** - Validação de CRM médico
- **Password** - Validação de senhas seguras
- **Name** - Validação de nomes

### Exceptions Customizadas

- **MedSchedulerException** - Exception base do sistema
- **UserNotFoundException** - Usuário não encontrado
- **InvalidCredentialsException** - Credenciais inválidas
- **DoctorNotFoundException** - Médico não encontrado
- **ScheduleNotFoundException** - Agendamento não encontrado
- **ScheduleConflictException** - Conflito de horário
- **ScheduleNotAvailableException** - Horário indisponível
- **ValidationException** - Erro de validação

### Validadores FluentValidation

- **UserCreateRequestValidator** - Validação de criação de usuário
- **UserLoginRequestValidator** - Validação de login
- **DoctorScheduleCreateRequestValidator** - Validação de criação de horário médico
- **DoctorScheduleUpdateRequestValidator** - Validação de atualização de horário médico
- **PatientScheduleCreateRequestValidator** - Validação de criação de agendamento
- **PatientScheduleBookRequestValidator** - Validação de reserva de horário

### Classes de Paginação

- **PagedResult<T>** - Resultado paginado com metadados
- **PagedRequest** - Parâmetros de paginação

### Migrações

Para criar uma nova migração:
```bash
dotnet ef migrations add NomeDaMigracao --project MedScheduler.Infra --startup-project MedScheduler.Api
```

Para aplicar migrações:
```bash
dotnet ef database update --project MedScheduler.Infra --startup-project MedScheduler.Api
```

## 🔐 Autenticação

O sistema utiliza **JWT (JSON Web Tokens)** para autenticação:

- **Chave de Assinatura**: Configurada em `appsettings.json`
- **Tempo de Expiração**: Configurável
- **Algoritmo**: HS256

### Configuração JWT

```json
{
  "Auth": {
    "Key": "sua-chave-secreta-aqui",
    "Issuer": "MedScheduler",
    "Audience": "MedScheduler-Users"
  }
}
```

### Configuração por Ambiente

O projeto possui diferentes arquivos de configuração para cada ambiente:

- **`appsettings.json`** - Configurações base
- **`appsettings.Development.json`** - Configurações de desenvolvimento
- **`appsettings.Staging.json`** - Configurações de staging
- **`appsettings.Production.json`** - Configurações de produção

### Variáveis de Ambiente

Para produção, use variáveis de ambiente para configurações sensíveis:

```bash
# Database
DB_HOST=your-database-host
DB_NAME=MedScheduler
DB_PORT=5432
DB_USER=your-database-user
DB_PASSWORD=your-database-password

# JWT
JWT_SECRET_KEY=your-super-secret-jwt-key-here

# Environment
ASPNETCORE_ENVIRONMENT=Production
```

## 📚 API Endpoints

### Autenticação
- `POST /api/v1/users/auth/login` - Login de usuário
- `POST /api/v1/users/create` - Registro de usuário

### Médicos (Requer autorização "Doctor")
- `POST /api/v1/doctor/schedule/create` - Criar horário disponível
- `GET /api/v1/doctor/schedule/all` - Listar todos os horários do médico
- `GET /api/v1/doctor/schedule/{id}` - Obter horário específico
- `PUT /api/v1/doctor/schedule/update` - Atualizar horário
- `DELETE /api/v1/doctor/schedule/{id}` - Excluir horário

### Pacientes (Requer autorização "Patient")
- `GET /api/v1/patient/schedules/available` - Listar horários disponíveis
- `POST /api/v1/patient/schedules/book` - Reservar horário
- `GET /api/v1/patient/schedules/my` - Listar meus agendamentos
- `GET /api/v1/patient/schedules/{id}` - Obter agendamento específico
- `POST /api/v1/patient/schedules/create` - Criar agendamento
- `DELETE /api/v1/patient/schedules/{id}` - Cancelar agendamento

## 🐳 Docker

### Executar com Docker

1. Construir a imagem:
```bash
docker build -t medscheduler-api -f MedScheduler.Api/Dockerfile .
```

2. Executar o container:
```bash
docker run -p 5000:5000 -p 5001:5001 medscheduler-api
```

## 📖 Documentação da API

Após executar o projeto, acesse:
- **Swagger UI**: `https://localhost:5000/swagger`
- **OpenAPI JSON**: `https://localhost:5000/swagger/v1/swagger.json`

## 🔧 Decisões Técnicas

### 1. **Clean Architecture**
- Separação clara de responsabilidades
- Independência de frameworks
- Testabilidade facilitada
- Manutenibilidade aprimorada

### 2. **Minimal APIs**
- Menos boilerplate code
- Performance otimizada
- Sintaxe mais limpa
- Fácil manutenção

### 3. **Entity Framework Core**
- Code First approach
- Migrations automáticas
- LINQ para consultas
- Suporte a múltiplos bancos

### 4. **JWT Authentication**
- Stateless authentication
- Escalabilidade
- Segurança robusta
- Padrão da indústria

### 5. **PostgreSQL**
- Open source
- Performance excelente
- Recursos avançados
- Suporte a JSON

## 🚨 Troubleshooting

### Erro de Conexão com Banco
- Verifique se o PostgreSQL está rodando
- Confirme a string de conexão
- Verifique as credenciais

### Erro de Migração
- Execute `dotnet ef database update`
- Verifique se o banco existe
- Confirme as permissões do usuário

### Erro de Build
- Execute `dotnet restore`
- Verifique a versão do .NET
- Limpe o cache: `dotnet clean`