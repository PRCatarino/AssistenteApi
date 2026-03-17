# AssinanteApi 

API REST desenvolvida por **Paulo** para gerenciamento de assinantes de uma plataforma digital.

## Tecnologias utilizadas

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / LocalDB
- Swagger (Swashbuckle)
- xUnit (testes unitários)

## Estrutura do projeto

```
AssinanteApi/
├── Controllers/        → Endpoints HTTP
├── DTOs/               → Entrada e saída de dados
├── Services/           → Regras de negócio
├── Data/               → Contexto do banco de dados
├── Program.cs          → Configuração da aplicação
└── appsettings.json    → Connection string

AssinanteApi.Domain/
└── Models/             → Entidades do banco

AssinanteApi.Tests/
└── TestesAssinantes.cs → Testes unitários
```

## ⚙️ Como rodar o projeto

### Pré-requisitos
- .NET 9 SDK instalado
- SQL Server ou LocalDB instalado

### 1. Clonar o repositório
```bash
git clone https://github.com/paulo/AssinanteApi.git
cd AssinanteApi
```

### 2. Configurar a connection string
Abra o arquivo `AssinanteApi/appsettings.json` e ajuste:
```json
{
  "ConnectionStrings": {
    "Default": "Server=(localdb)\\MSSQLLocalDB;Database=assinanteapi;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### 3. Criar o banco de dados
No Console do Gerenciador de Pacotes do Visual Studio:
```powershell
Add-Migration InitialCreate -Project AssinanteApi -StartupProject AssinanteApi
Update-Database -Project AssinanteApi -StartupProject AssinanteApi
```

### 4. Rodar a aplicação
```
F5 no Visual Studio
```

### 5. Acessar o Swagger
```
https://localhost:{porta}/swagger
```

## Endpoints

| Método | Rota | Descrição | Status |
|--------|------|-----------|--------|
| GET | /api/assinante | Lista todos os assinantes ativos | 200 |
| GET | /api/assinante/{id} | Detalhes de um assinante ativo | 200 / 404 |
| POST | /api/assinante | Cria novo assinante | 201 / 400 |
| PUT | /api/assinante/{id} | Edita um assinante ativo | 200 / 400 / 404 |
| PATCH | /api/assinante/{id}/desativar | Desativa um assinante | 200 / 404 |
| DELETE | /api/assinante/{id} | Exclui um assinante do banco | 200 / 404 |

##  Exemplo de requisição

### POST /api/assinante
```json
{
  "nomeCompleto": "João Silva",
  "email": "joao@email.com",
  "dataInicioAssinatura": "2024-01-01T00:00:00Z",
  "plano": 1,
  "valorMensal": 29.90
}
```

### Planos disponíveis
| Valor | Plano |
|-------|-------|
| 1 | Básico |
| 2 | Padrão |
| 3 | Premium |

##  Regras de negócio

- Nome completo é obrigatório
- E-mail deve ter formato válido
- E-mail deve ser único no sistema
- Data de início não pode ser maior que a data atual
- Valor mensal deve ser maior que zero
- Tempo de assinatura não pode ser zero
- Listagem, edição e visualização retornam apenas assinantes ativos
- Desativar faz soft delete (marca como inativo)
- Excluir remove permanentemente do banco

## Rodar os testes

```
Ctrl+R, A no Visual Studio
```

Ou pelo menu:
```
Teste → Executar Todos os Testes
```

### Testes implementados
-  Criar assinante com nome vazio → erro
-  Criar assinante com email vazio → erro
-  Criar assinante com email inválido → erro
-  Criar assinante com data futura → erro
-  Criar assinante com valor zero → erro
-  Criar assinante com tempo de assinatura zero → erro
-  Criar assinante com dados válidos → sucesso
-  Buscar assinante inexistente → erro
-  Atualizar assinante inexistente → erro
-  Desativar assinante inexistente → erro
- Deletar assinante inexistente → erro

## Autor

Desenvolvido por **Paulo**