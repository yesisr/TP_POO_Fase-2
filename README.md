# Sistema de Gestão de Obra de Construção Civil

## 📝 Sobre o Projeto

Este projeto é uma solução em **C# (.NET)** desenvolvida para auxiliar na gestão financeira e logística de obras de construção civil. O sistema permite o controlo detalhado de custos, gestão de stocks, alocação de mão de obra e controlo de frota de veículos.

O projeto foi estruturado seguindo rigorosamente os paradigmas da **Programação Orientada a Objetos**, focando-se na modularidade, encapsulamento e tratamento robusto de exceções.

## 🚀 Funcionalidades (Fase 2)

O sistema evoluiu de uma biblioteca de classes para uma aplicação de consola completa com as seguintes capacidades:

### 📦 Gestão de Recursos

- **Gestão de Armazéns:** Criação de múltiplos armazéns e controlo de stock de materiais.
- **Materiais:** Adição de materiais com validação de quantidades e cálculo de custos.
- **Mão de Obra:** Registo de trabalhadores, distinguindo entre **Internos** e **Subcontratados**.
- **Frota:** Registo de veículos e controlo de horas de utilização (com arredondamento automático para cima).

### 💰 Gestão Financeira

- **Cálculo de Custos em Tempo Real:** Agregação automática de custos de materiais, mão de obra e máquinas.
- **Controlo Orçamental:** Comparação entre o orçamento estimado e o custo real (Variação Orçamental).
- **Relatórios:** Geração de relatórios financeiros detalhados na consola.

### 💾 Persistência de Dados

- **Save/Load:** O sistema permite guardar e carregar o estado completo da obra (incluindo todas as listas e configurações) utilizando **Serialização Binária**.
- Os dados são mantidos entre execuções.

### 🛡️ Robustez

- **Tratamento de Erros:** Sistema protegido contra inputs inválidos (ex: stock negativo, matrículas duplicadas) através de exceções personalizadas.

## 🛠️ Arquitetura e Tecnologias

- **Linguagem:** C# (.NET 9.0)
- **Paradigma:** POO (Herança, Polimorfismo, Abstração, Encapsulamento)
- **Testes:** xUnit (Cobertura de lógica de negócio crítica)
- **Persistência:** `DataContractSerializer` (XML/Binary)

### Principais Interfaces

O projeto utiliza interfaces para garantir o desacoplamento:

- `ICostable`: Para itens que geram despesa.
- `IStorable`: Para itens geridos em stock.
- `IIdentifiable`: Para entidades com código único.
- `IDescribable`: Para entidades com descrição.

## 🧪 Testes Unitários (Pasta Tests)

A lógica de negócio foi validada através de testes unitários com **xUnit**, garantindo a integridade de:

- Cálculos de custos totais.
- Lógica de arredondamento de horas de veículos (`Math.Ceiling`).
- Validação de regras de negócio (ex: impedir veículos duplicados).
- Lançamento correto de exceções customizadas.

## 🧑‍💻 Autor

- **Bruno Paiva** - a31496@alunos.ipca.pt