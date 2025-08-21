# JsonConfigurationExtractor

Console application em C# para processar arquivos JSON de configuração de seeds, extraindo apenas os dados essenciais (`code`, `text`, `value`) e mantendo a hierarquia necessária.

## Funcionalidades

### ✅ Implementadas
- **Processamento Recursivo**: Navega por todos os objetos e arrays aninhados
- **Extração Seletiva**: Mantém apenas objetos com campos `code`, `text`, `value`
- **Processamento em Lote**: Processa todos os arquivos JSON de um diretório
- **Preservação de Hierarquia**: Mantém a estrutura dos objetos pai necessários
- **Logs Detalhados**: Modo verbose para acompanhar o processamento
- **Tratamento de Erros**: Tratamento robusto de erros durante o processamento
- **Extração do Banco de Dados**: Buscar JSONs no banco Azure SQL Server e salvar em diretório especificado

### 🔮 Futuras
- **Extração do Banco de Dados**: Buscar JSONs no banco e salvar em diretório especificado

## Estrutura do Projeto

```
JsonConfigurationExtractor/
├── Core/
│   └── JsonProcessor.cs          # Coordenador principal do processamento
├── Services/
│   ├── JsonCleaner.cs            # Lógica de limpeza recursiva do JSON
│   ├── DatabaseExtractor.cs      # Extração de JSONs do banco de dados
│   ├── ILogger.cs                # Interface para logging
│   └── ConsoleLogger.cs          # Implementação de logging no console
├── Models/
│   ├── ProcessingResult.cs       # Modelo para resultados do processamento
│   └── AppSettings.cs            # Configurações da aplicação
├── Program.cs                     # Ponto de entrada com menu e comandos
├── appsettings.json              # Configurações do banco de dados
└── JsonConfigurationExtractor.csproj
```

## Como Usar

### Pré-requisitos
- .NET 8.0 ou superior
- Arquivos JSON de configuração para processar

### Instalação e Execução

1. **Clone e compile o projeto:**
```bash
git clone <repository-url>
cd JsonConfigurationExtractor
dotnet build
```

2. **Execute o processamento:**
```bash
# Processar diretório com configurações padrão
dotnet run -- process --input-dir "C:\Configs"

# Especificar diretório de saída
dotnet run -- process --input-dir "C:\Configs" --output-dir "C:\Output"

# Usar sufixo personalizado
dotnet run -- process --input-dir "C:\Configs" --suffix "_Extracted"

# Modo verbose para logs detalhados
dotnet run -- process --input-dir "C:\Configs" --verbose
```

### Parâmetros Disponíveis

| Parâmetro | Descrição | Obrigatório | Padrão |
|-----------|-----------|-------------|---------|
| `--input-dir` | Diretório com arquivos JSON | ✅ | - |
| `--output-dir` | Diretório de saída | ❌ | `{input}_Cleaned` |
| `--suffix` | Sufixo dos arquivos de saída | ❌ | `_Cleaned` |
| `--verbose` | Modo verbose para logs detalhados | ❌ | `false` |

## Exemplo de Transformação

### Entrada (JSON Original)
```json
{
  "code": "BIKE-MULTIPLE-PERIL",
  "questions": [
    {
      "code": "MODALITY",
      "text": [{"text": "Modalidade"}],
      "type": "Code",
      "integrations": [...],
      "expressions": {...},
      "answers": [
        {
          "value": "BIKE-MULTIPLE-PERIL",
          "text": [{"text": "Bike"}],
          "factor": 1.0,
          "pipelines": [...]
        }
      ]
    }
  ]
}
```

### Saída (JSON Limpo)
```json
{
  "code": "BIKE-MULTIPLE-PERIL",
  "questions": [
    {
      "code": "MODALITY",
      "text": [{"text": "Modalidade"}],
      "answers": [
        {
          "value": "BIKE-MULTIPLE-PERIL",
          "text": [{"text": "Bike"}]
        }
      ]
    }
  ]
}
```

## Algoritmo de Extração

1. **Identificação**: Localiza objetos com campos `code`, `text`, `value`
2. **Preservação Hierárquica**: Mantém o caminho até a raiz para objetos válidos
3. **Limpeza Seletiva**: Remove campos não essenciais dos objetos válidos
4. **Processamento Recursivo**: Aplica a lógica em todos os níveis aninhados
5. **Otimização**: Remove arrays vazios e objetos sem conteúdo relevante

## Campos Mantidos

### ✅ Essenciais
- `code`: Identificador do item
- `text`: Texto descritivo
- `value`: Valor do item

### ❌ Removidos
- `integrations`, `expressions`, `conditions`
- `properties`, `pipelines`, `source`
- `type`, `flags`, `variantMode`
- E outros campos técnicos/operacionais

## Casos Especiais Tratados

- **Arrays Vazios**: Removidos após limpeza
- **Objetos Mistos**: Preservados se contiverem campos essenciais
- **Estruturas Complexas**: Processamento recursivo ilimitado
- **Tipos de Dados**: Preservação de strings, números e booleanos

## Logs e Monitoramento

### Modo Normal
```
[INFO] Iniciando processamento...
[INFO] Encontrados 3 arquivo(s) JSON para processar
[INFO] Processando arquivo: config1.json
[INFO] Arquivo processado com sucesso: config1_Cleaned_15-12-2024_14-30-25.json
[INFO] Processamento concluído. Processados: 3, Erros: 0
```

### Modo Verbose
```
[INFO] Iniciando processamento...
[INFO] Encontrados 3 arquivo(s) JSON para processar
[INFO] Processando arquivo: config1.json
[INFO] Arquivo lido: 45,230 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO]   Campo removido: integrations
[INFO]   Campo removido: expressions
[INFO]   Campo essencial mantido: code
[INFO]   Campo essencial mantido: text
[INFO]   Array filho processado: questions (15 itens)
[INFO] Limpeza concluída
[INFO] JSON limpo serializado: 12,450 bytes
[INFO] Taxa de compressão: 27.5%
[INFO] Arquivo processado com sucesso: config1_Cleaned_15-12-2024_14-30-25.json
```

## Extração do Banco de Dados

### Configuração

1. **Configure a connection string** no arquivo `appsettings.json`:
```json
{
  "DatabaseConnection": {
    "ConnectionString": "Server=your-azure-sql-server.database.windows.net;Database=your-database;User Id=your-username;Password=your-password;TrustServerCertificate=true;"
  }
}
```

2. **Ou use o parâmetro** `--connection-string` para fornecer a connection string diretamente.

### Uso via Linha de Comando

```bash
# Extrair configurações usando appsettings.json
dotnet run -- extract-db --output-dir "C:\Configs\RiskAnalysisConfiguration"

# Extrair com connection string personalizada
dotnet run -- extract-db --output-dir "C:\Configs" --connection-string "your-connection-string"

# Modo verbose para logs detalhados
dotnet run -- extract-db --output-dir "C:\Configs" --verbose
```

### Uso via Menu Interativo

Execute o aplicativo sem parâmetros e escolha a opção `[2] Extrair configurações do banco de dados`.

### Funcionalidades

- **Conexão Automática**: Testa a conexão antes de iniciar a extração
- **Query Otimizada**: Busca configurações ativas com JOINs otimizados
- **Tratamento de Arquivos**: Deleta arquivos existentes e cria novos
- **Formatação JSON**: Expande JSONs minificados para formatação legível
- **Logs Detalhados**: Acompanha todo o processo de extração

### Estrutura da Query

A aplicação executa a seguinte query para extrair as configurações:

```sql
SELECT
    o.Code as fileName,
    rac.Configuration as fileContent
FROM Operation o
         INNER JOIN Modality m ON o.ModalityId = m.Id
         INNER JOIN Product p ON m.ProductId = p.Id
         INNER JOIN Segment s ON p.SegmentId = s.Id
         INNER JOIN OperationConfig oc ON o.Id = oc.OperationId
         INNER JOIN OperationConfigRiskAnalysisConfig ocrac ON oc.Id = ocrac.OperationConfigurationsId
         INNER JOIN RiskAnalysisConfig rac ON ocrac.RiskAnalysisConfigurationsId = rac.Id
WHERE o.Active = 1
  AND oc.Active = 1
  AND rac.Active = 1
ORDER BY o.Code, oc.Version DESC, rac.Version DESC;
```

## Tratamento de Erros

- **Arquivo não encontrado**: Log de erro e continuação do processamento
- **JSON inválido**: Log de erro detalhado e pular arquivo
- **Erro de permissão**: Log de erro e pular arquivo
- **Erro de serialização**: Log de erro e pular arquivo
- **Erro de conexão**: Teste de conexão antes da extração
- **Erro de banco**: Log detalhado e tratamento de exceções

## Performance

- **Processamento Assíncrono**: I/O não-bloqueante para arquivos e banco
- **Streaming de JSON**: Processamento eficiente de arquivos grandes
- **Otimização de Memória**: Limpeza incremental para estruturas complexas
- **Logs Condicionais**: Modo verbose opcional para produção
- **Conexão de Banco**: Reutilização de conexões e comandos

## Exemplos de Uso Avançado

### Processamento com Configurações Personalizadas
```bash
# Processar com sufixo personalizado e diretório específico
dotnet run -- process \
  --input-dir "C:\Configs\Produção" \
  --output-dir "C:\Output\Limpos" \
  --suffix "_Essencial" \
  --verbose
```

### Extração do Banco com Configurações Específicas
```bash
# Extrair para diretório específico com logs detalhados
dotnet run -- extract-db \
  --output-dir "C:\Configs\Produção" \
  --verbose
```

### Integração em Scripts
```bash
# Processar múltiplos diretórios
for dir in "C:\Configs\*"; do
  dotnet run -- process --input-dir "$dir" --verbose
done
```

## Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## Suporte

Para dúvidas ou problemas:
1. Verifique os logs com `--verbose`
2. Consulte a documentação
3. Abra uma issue no repositório

---

**Desenvolvido com ❤️ para extrair o essencial dos seus JSONs de configuração!**