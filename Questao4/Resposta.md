# Questão 4 – Modelagem de Banco de Dados

## Modelo Lógico

O modelo foi construído considerando os seguintes requisitos:

- Um cliente pode possuir vários telefones;
- Cada telefone possui um tipo;
- Novos tipos de telefone podem ser cadastrados;
- Cada cliente pertence a um estado brasileiro;
- Novos estados podem ser cadastrados.

### Tabelas

#### Estado

| Campo | Tipo | Chave |
|---------|---------|---------|
| IdEstado | INT | PK |
| CodigoUF | CHAR(2) | |
| Nome | VARCHAR(100) | |

#### Cliente

| Campo | Tipo | Chave |
|---------|---------|---------|
| IdCliente | INT | PK |
| RazaoSocial | VARCHAR(200) | |
| Cnpj | VARCHAR(18) | |
| Email | VARCHAR(150) | |
| IdEstado | INT | FK |

#### TipoTelefone

| Campo | Tipo | Chave |
|---------|---------|---------|
| IdTipoTelefone | INT | PK |
| Descricao | VARCHAR(50) | |

#### Telefone

| Campo | Tipo | Chave |
|---------|---------|---------|
| IdTelefone | INT | PK |
| Numero | VARCHAR(20) | |
| IdCliente | INT | FK |
| IdTipoTelefone | INT | FK |

## Relacionamentos

- Estado (1) → (N) Cliente
- Cliente (1) → (N) Telefone
- TipoTelefone (1) → (N) Telefone

## Consulta SQL

A consulta abaixo retorna o código, a razão social e os telefones dos clientes localizados no estado de São Paulo (SP):

```sql
SELECT
    c.IdCliente AS Codigo,
    c.RazaoSocial,
    t.Numero AS Telefone
FROM Cliente c
INNER JOIN Estado e
    ON c.IdEstado = e.IdEstado
INNER JOIN Telefone t
    ON t.IdCliente = c.IdCliente
WHERE e.CodigoUF = 'SP';