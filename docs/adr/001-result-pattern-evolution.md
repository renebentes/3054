# ADR 001: Evolução Arquitetural do Result Pattern (`Dima.Core`)

- **Status:** Aceito / Em Evolução
- **Data:** Novembro de 2026
- **Contexto Técnico:** C# / .NET, DDD, Result Pattern, Guard Clauses

---

## 1. Contexto e Problema

Para evitar o controle de fluxo baseado em exceções em cenários previsíveis de negócio (como entidade não encontrada ou falha de validação), o núcleo da aplicação (`Dima.Core`) adota o **Result Pattern**, reservando `Ensure` e `DomainException` como última barreira de proteção para invariantes de domínio.

Na implementação inicial (`Estágio 1`), o padrão foi modelado através de uma hierarquia de classes onde `Result` herdava de `Result<Result>`:

- **Violação do Princípio de Substituição de Liskov (LSP) e Quebra de Contrato:** Um resultado sem valor (`Result`) expunha a propriedade `Value` herdada de `Result<Result>`, lançando `InvalidOperationException` em tempo de execução.
- **Conversão Implícita Insegura:** O operador `implicit operator Result<TValue>(Result result)` permitia converter `Result.Success()` (sem valor) em um `Result<TValue>` com `_value = default!`, quebrando contratos não-anuláveis e gerando risco de `NullReferenceException`.
- **Alocações Desnecessárias na Heap:** O uso de classes alocava objetos a cada retorno de operação, mesmo nos caminhos de sucesso.
- **Inversão de Herança Descartada:** Embora inverter para `Result<TValue> : Result` reduzisse o código duplicado, ainda permitiria _upcasting_ silencioso (`Result r = Result.Success(10L)`), descartando o valor carregado.

---

## 2. Decisão Arquitetural (Estágio 2 — Atual)

Optamos por **eliminar completamente a herança entre `Result` e `Result<TValue>`**, transformando-os em tipos por valor independentes (`readonly record struct`) unificados exclusivamente pelo contrato `IResult`:

1. **Contrato Polimórfico Único (`IResult`):** Expõe apenas `Status`, `IsSuccess`, `IsFailure` e `IReadOnlyList<Error> Errors`. Permite que _Minimal APIs_, _Middlewares_ e _Pipeline Behaviors_ inspecionem qualquer resultado sem acoplamento ao tipo de retorno.
2. **Tipos Irmãos com `readonly record struct`:** `Result` e `Result<TValue>` não possuem relação de herança. As fábricas estáticas (`Success`, `Created`, `Invalid`, `NotFound`, `Failure`, `NoContent`) ficam centralizadas em `Result` para manter a ergonomia no IntelliSense.
3. **Proteção contra Estado Padrão (`default`):** O `enum ResultStatus` define `Failure = 0`, garantindo que qualquer instância não inicializada (`default(Result)`) seja tratada como falha por padrão.
4. **Trava na Conversão Implícita:** O operador `implicit operator Result<TValue>(Result result)` valida `if (result.IsSuccess)` e lança `InvalidOperationException`, permitindo conversão implícita apenas para propagação de falhas entre camadas.
5. **Alocação Zero no Caminho Feliz:** Como `_errors` permanece `null` em cenários de sucesso e `Errors` retorna `[]` (`Array.Empty<Error>()`), nenhuma memória é alocada na _heap_.

---

## 3. Alternativas Consideradas

### Por que não usar apenas `record` (`record class`)?

Embora `sealed record` ofereça igualdade estrutural e sintaxe concisa, ele foi descartado em favor de `readonly record struct` pelos seguintes motivos:

- **Segurança contra Nulidade:** Por ser um tipo de referência, um `record class` pode assumir o valor `null` em retornos de _mocks_ ou fronteiras externas, exigindo validações defensivas contra `NullReferenceException`. Um `struct` nunca é nulo.
- **Alocação na Heap (GC Pressure):** Resultados são envelopes efêmeros criados a cada operação de domínio ou caso de uso. Instanciar objetos na _heap_ para cada retorno de sucesso gera pressão desnecessária no _Garbage Collector_, enquanto a _struct_ opera na _stack_ com custo zero.
- **Ausência de Herança:** A principal vantagem de um `record class` sobre um `record struct` é o suporte a hierarquias de herança. Como a herança entre resultados foi eliminada por violar o LSP, o `readonly record struct` oferece a mesma igualdade por valor sem o custo de alocação.

---

## 4. Visão de Futuro (Estágio 3 — Migração para C# 15 / .NET 11)

Com o lançamento do **C# 15 / .NET 11**, a linguagem introduziu suporte nativo a **Union Types** (`union` / `[Union]` + `IUnion`) com verificação de exaustividade (_exhaustive pattern matching_) em tempo de compilação.

O design atual (`Estágio 2`) prepara o terreno diretamente para essa evolução:

- **Eliminação de Checagens em Tempo de Execução:** Em vez de depender de `ResultStatus` e da propriedade `Value` (que lança exceção se acessada em caso de falha), o `Result<TValue>` poderá ser modelado como uma _Union_ fechada de casos distintos (`TValue`, `Created<TValue>`, `NoContent`, `Invalid`, `NotFound`, `Failure`).
- **Exaustividade Garantida pelo Compilador:** Expressões `switch` na borda da aplicação (ex: mapeamento para HTTP) exigirão o tratamento explícito de todos os casos possíveis sem necessidade de braço `default` ou descarte `_`.
- **Preservação do Zero-Boxing:** Como a sintaxe declarativa `public union` armazena o estado em `object? Value` (gerando _boxing_ para tipos por valor como `long`), a evolução poderá utilizar uma `readonly record struct` customizada decorada com `[Union]` e métodos `TryGetValue`, preservando a característica _zero-allocation_ conquistada no Estágio 2.

---

## 5. Consequências

### Positivas

- **Segurança de Tipos e Nulidade:** Impossibilidade de _upcasting_ acidental, de retorno `null` ou de conversão silenciosa de sucesso sem valor para `Result<TValue>`.
- **Performance:** Redução de pressão no _Garbage Collector_ nos fluxos de domínio e aplicação.
- **Igualdade por Valor:** Suporte nativo a comparação estrutural (`==` e `Equals`), simplificando asserções em testes unitários.
- **Caminho de Migração Limpo:** A assinatura pública dos _Handlers_ (`IRequestHandler<TRequest, Result<TValue>>`) permanece inalterada entre o Estágio 2 e o Estágio 3.

### Negativas / Trade-offs

- **Boxing na Fronteira HTTP:** Ao passar `Result` ou `Result<TValue>` para métodos que recebem a interface `IResult` (como `ToHttpResult`), ocorre _boxing_ da _struct_. O impacto é considerado desprezível por ocorrer apenas uma vez por requisição na camada de apresentação.
- **Duplicação Interna Mínima:** As propriedades `IsSuccess`, `IsFailure` e `Errors` são implementadas em ambas as _structs_ devido à ausência de herança, um custo intencional para preservar o LSP.
