# Testes Unitários — Calculadora de IMC (xUnit e MSTest)

Projeto de testes de back-end desenvolvido durante o curso de Programador Fullstack (SENAI), na disciplina de Testes de Back-End.

## Contexto

A **NutriVitta**, empresa do ramo de nutrição, contratou a **Testful** para desenvolver um sistema de cálculo do Índice de Massa Corporal (IMC) para uso em atendimentos clínicos. Como responsável pela qualidade do software, minha tarefa foi projetar e implementar os testes unitários que garantem a integridade do cálculo e da classificação do IMC, segundo a tabela oficial da Abeso (2017):

| Classificação        | Faixa de IMC        |
|-----------------------|---------------------|
| Abaixo do peso         | < 18,5              |
| Peso normal            | 18,5 – 24,9         |
| Sobrepeso              | 25 – 29,9            |
| Obesidade Grau I       | 30 – 34,9            |
| Obesidade Grau II      | 35 – 39,9            |
| Obesidade Grau III     | > 39,9               |

## Estrutura do repositório

Cada pasta contém um projeto .NET independente com:
- `imc.cs` — classe `IMC` com os métodos `Calcular_IMC()` e `Classificar_IMC()`
- `UnitTest1.cs` — os testes unitários
- `.csproj` — configuração do projeto de testes

## O problema encontrado

Os arquivos de teste fornecidos originalmente continham um erro de **desenho de teste**: o método `Teste_Categoria_IMC` usava `[Theory]`/`[DataTestMethod]` para verificar as 6 categorias de classificação, mas **peso e altura eram fixos** em todos os casos (80 kg / 1,60 m → IMC 31,25 → "Obesidade Grau I"). Ou seja, o teste comparava a mesma pessoa contra 6 categorias diferentes, quando só uma delas podia estar correta.

**Resultado original:** 5 falhas e apenas 2 aprovados — não porque o sistema estava errado, mas porque o teste não cobria os cenários que dizia cobrir.

### Correção aplicada

Reescrevi os casos de teste para que cada categoria seja validada com **seu próprio cenário de entrada** (peso e altura), garantindo cobertura real das 6 faixas:

| Peso (kg) | Altura (m) | IMC calculado | Categoria esperada    |
|-----------|------------|---------------|------------------------|
| 80        | 1,60       | 31,25         | (teste de cálculo puro) |
| 50        | 1,70       | 17,30         | Abaixo do peso          |
| 65        | 1,70       | 22,49         | Peso normal             |
| 75        | 1,70       | 25,95         | Sobrepeso               |
| 90        | 1,70       | 31,14         | Obesidade Grau I        |
| 105       | 1,70       | 36,33         | Obesidade Grau II       |
| 120       | 1,70       | 41,52         | Obesidade Grau III      |

**Resultado após a correção:** 7 testes, 0 falhas, nas duas versões (xUnit e MSTest).

## Como rodar os testes

Pré-requisito: [.NET SDK](https://dotnet.microsoft.com/download) instalado.

```bash
# Versão xUnit
cd atividade_imc_xunit
dotnet test

# Versão MSTest
cd atividade_imc_mstest
dotnet test
```

## Principais aprendizados

- Um teste que "passa" não garante que o sistema está correto — é preciso garantir que o **desenho do teste** de fato exercita os cenários que ele afirma cobrir.
- `Theory`/`DataTestMethod` são úteis para reduzir duplicação de código, mas exigem atenção: os parâmetros precisam variar as **entradas relevantes**, não só o valor esperado.
- Comparação prática entre os frameworks **xUnit** (`[Theory]`, `[InlineData]`, `Assert.Equal`) e **MSTest** (`[DataTestMethod]`, `[DataRow]`, `Assert.AreEqual`).

## Tecnologias utilizadas

- C# / .NET
- xUnit
- MSTest
- VS Code + extensões C# e .NET Core Test Explorer
