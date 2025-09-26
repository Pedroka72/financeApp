# 💰 FinanceApp

Um sistema de **Controle Financeiro Pessoal** desenvolvido em **.NET 8**.

---

## 🚀 Tecnologias
- .NET 8 Web API
- Entity Framework Core
- SQL Server
- Swagger
- Arquitetura em camadas (API, Core, Infrastructure)

---

## 📌 Funcionalidades (MVP)
- Cadastro de usuários (com autenticação JWT)
- Categorias de receitas e despesas
- Registro de transações (receitas e despesas)
- Dashboard com saldo e gráficos
- Exportação de relatórios (PDF/Excel)

---

## ⚙️ Como rodar o projeto

### 1. Clone o repositório
```bash
git clone https://github.com/seu-usuario/FinanceApp.git
cd FinanceApp
```

### 2. Restaure os pacotes
```bash
dotnet restore
```

### 3. Configure o banco de dados
- Atualize a string de conexão no arquivo `appsettings.json` conforme seu ambiente SQL Server.

### 4. Rode as migrations para criar as tabelas
```bash
dotnet ef database update
```

### 5. Execute a API
```bash
dotnet run
```

Acesse a documentação Swagger em `http://localhost:5000/swagger` (ou porta configurada).
