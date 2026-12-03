# DemoJsonConverterWarning

Projeto de demonstração dos problemas que podem ocorrer com conversores JSON personalizados (`JsonConverter`) após a migração para o .NET 10.

O repositório contém dois projetos:

- **DemoJsonConverterWarning.Net8:** exemplo utilizando .NET 8.
- **DemoJsonConverterWarning.Net10:** exemplo utilizando .NET 10, reproduzindo o problema e apresentando as possíveis correções.

## Como executar

Pré-requisitos: .NET 8 SDK e .NET 10 SDK.

Execute cada aplicação em um terminal:

```bash
dotnet run --project DemoJsonConverterWarning.Net8
```

```bash
dotnet run --project DemoJsonConverterWarning.Net10
```

As aplicações disponibilizam o endpoint `POST /people`.

## Como reproduzir

Envie uma requisição para o endpoint utilizando o payload disponibilizado no arquivo `payload.json`:

```bash
curl -X POST http://localhost:7032/people \
  -H "Content-Type: application/json" \
  --data-binary @payload.json
```

> Ajuste a porta (`7032`) conforme a URL exibida ao iniciar a aplicação. Utilize o payload grande do projeto para aumentar a possibilidade de reproduzir o cenário. Como o comportamento depende da segmentação dos dados durante a leitura, a exceção pode não ocorrer em todas as execuções.

## Artigo

Para entender o motivo do problema, acompanhar a reprodução e conhecer as alternativas de correção, confira o artigo:

**[Vai migrar sua aplicação para .NET 10? Cuidado com seus JsonConverter!](LINK_DO_ARTIGO)** (Em breve link aqui)
