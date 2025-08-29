# BackendTest

Projeto de teste backend utilizando **.NET**, **Entity Framework Core** e **PostgreSQL**.

---

## 📌 Estrutura do Projeto

- **Model**: contém as entidades do domínio (`Entregador`, `Bike`, etc.).
- **Repositories**: abstraem a comunicação com o banco de dados.
- **Controllers**: expõem as rotas da API.
- **Infrastructure**: configuração do `DbContext` e conexão com o banco.

---

## 📦 Entidades

### 🚴‍♂️ Entregador
Representa o entregador do sistema.

| Campo             | Tipo      | Obrigatório | Observação                  |
|-------------------|----------|-------------|-----------------------------|
| Id                | int      | Sim         | Identificador (único)       |
| Nome              | string   | Sim         |                             |
| Cnpj              | string   | Sim         | Único                       |
| DataNascimento    | DateTime | Sim         |                             |
| NumeroCnh         | string   | Sim         | Único                       |
| TipoCnh           | string   | Sim         | Ex: A, B, AB                |
| ImagemCnh         | string?  | Não         | URL/Path da imagem da CNH   |

### 🏍️ Bike
Representa a moto disponível para entregas.

| Campo   | Tipo    | Obrigatório | Observação           |
|---------|---------|-------------|----------------------|
| Id      | int     | Sim         | Identificador (único)|
| Year    | int     | Sim         | Ano do modelo        |
| Model   | string  | Sim         | Modelo da moto       |
| License | string  | Sim         | Placa (única)        |

---

## ⚙️ Como rodar o projeto

### 1. Clonar o repositório
```bash
git clone https://github.com/PedroSantanaRocha/BackendDesafio
cd BackendTest
