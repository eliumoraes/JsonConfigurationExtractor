# Exemplos de Uso do JsonConfigurationExtractor

## Cenário 1: Processamento Básico

### Comando
```bash
dotnet run -- process --input-dir "C:\Configs\BikeInsurance"
```

### Resultado Esperado
```
JsonConfigurationExtractor
=========================

Iniciando processamento...
Diretório de entrada: C:\Configs\BikeInsurance
Diretório de saída: C:\Configs\BikeInsurance_Cleaned
Sufixo: _Cleaned
Modo verbose: False

[INFO] Encontrados 1 arquivo(s) JSON para processar
[INFO] Processando arquivo: RiskAnalysisConfiguration.json
[INFO] Arquivo processado com sucesso: RiskAnalysisConfiguration_Cleaned_15-12-2024_14-30-25.json
[INFO] Processamento concluído. Processados: 1, Erros: 0
Processamento concluído com sucesso!
```

## Cenário 2: Processamento com Modo Verbose

### Comando
```bash
dotnet run -- process --input-dir "C:\Configs\BikeInsurance" --verbose
```

### Resultado Esperado
```
JsonConfigurationExtractor
=========================

Iniciando processamento...
Diretório de entrada: C:\Configs\BikeInsurance
Diretório de saída: C:\Configs\BikeInsurance_Cleaned
Sufixo: _Cleaned
Modo verbose: True

[INFO] Encontrados 1 arquivo(s) JSON para processar
[INFO] Processando arquivo: RiskAnalysisConfiguration.json
[INFO] Arquivo lido: 225,170 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO]   Campo essencial mantido: code
[INFO]   Array filho processado: questions (25 itens)
[INFO]     Campo essencial mantido: code
[INFO]     Campo removido: integrations
[INFO]     Campo essencial mantido: text
[INFO]     Campo removido: type
[INFO]     Array filho processado: answers (3 itens)
[INFO]       Campo essencial mantido: value
[INFO]       Campo essencial mantido: text
[INFO]       Campo removido: pipelines
[INFO]       Campo removido: integrationValue
[INFO]     Campo removido: pipelines
[INFO]     Campo removido: expressions
[INFO]     Campo removido: conditions
[INFO]   Limpeza concluída
[INFO] JSON limpo serializado: 45,230 bytes
[INFO] Taxa de compressão: 20.1%
[INFO] Arquivo processado com sucesso: RiskAnalysisConfiguration_Cleaned_15-12-2024_14-30-25.json
[INFO] Processamento concluído. Processados: 1, Erros: 0
Processamento concluído com sucesso!
```

## Cenário 3: Diretório de Saída Personalizado

### Comando
```bash
dotnet run -- process --input-dir "C:\Configs\BikeInsurance" --output-dir "C:\Output\CleanConfigs"
```

### Resultado Esperado
```
JsonConfigurationExtractor
=========================

Iniciando processamento...
Diretório de entrada: C:\Configs\BikeInsurance
Diretório de saída: C:\Output\CleanConfigs
Sufixo: _Cleaned
Modo verbose: False

[INFO] Diretório de saída criado: C:\Output\CleanConfigs
[INFO] Encontrados 1 arquivo(s) JSON para processar
[INFO] Processando arquivo: RiskAnalysisConfiguration.json
[INFO] Arquivo processado com sucesso: RiskAnalysisConfiguration_Cleaned_15-12-2024_14-30-25.json
[INFO] Processamento concluído. Processados: 1, Erros: 0
Processamento concluído com sucesso!
```

## Cenário 4: Sufixo Personalizado

### Comando
```bash
dotnet run -- process --input-dir "C:\Configs\BikeInsurance" --suffix "_Essencial"
```

### Resultado Esperado
```
JsonConfigurationExtractor
=========================

Iniciando processamento...
Diretório de entrada: C:\Configs\BikeInsurance
Diretório de saída: C:\Configs\BikeInsurance_Essencial
Sufixo: _Essencial
Modo verbose: False

[INFO] Diretório de saída criado: C:\Configs\BikeInsurance_Essencial
[INFO] Encontrados 1 arquivo(s) JSON para processar
[INFO] Processando arquivo: RiskAnalysisConfiguration.json
[INFO] Arquivo processado com sucesso: RiskAnalysisConfiguration_Essencial_15-12-2024_14-30-25.json
[INFO] Processamento concluído. Processados: 1, Erros: 0
Processamento concluído com sucesso!
```

## Cenário 5: Processamento de Múltiplos Arquivos

### Estrutura de Diretório
```
C:\Configs\MultipleProducts\
├── BikeInsurance.json
├── CarInsurance.json
├── HomeInsurance.json
└── LifeInsurance.json
```

### Comando
```bash
dotnet run -- process --input-dir "C:\Configs\MultipleProducts" --verbose
```

### Resultado Esperado
```
JsonConfigurationExtractor
=========================

Iniciando processamento...
Diretório de entrada: C:\Configs\MultipleProducts
Diretório de saída: C:\Configs\MultipleProducts_Cleaned
Sufixo: _Cleaned
Modo verbose: True

[INFO] Encontrados 4 arquivo(s) JSON para processar
[INFO] Processando arquivo: BikeInsurance.json
[INFO] Arquivo lido: 225,170 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO] Limpeza concluída
[INFO] JSON limpo serializado: 45,230 bytes
[INFO] Taxa de compressão: 20.1%
[INFO] Arquivo processado com sucesso: BikeInsurance_Cleaned_15-12-2024_14-30-25.json

[INFO] Processando arquivo: CarInsurance.json
[INFO] Arquivo lido: 189,450 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO] Limpeza concluída
[INFO] JSON limpo serializado: 38,120 bytes
[INFO] Taxa de compressão: 20.1%
[INFO] Arquivo processado com sucesso: CarInsurance_Cleaned_15-12-2024_14-30-25.json

[INFO] Processando arquivo: HomeInsurance.json
[INFO] Arquivo lido: 156,780 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO] Limpeza concluída
[INFO] JSON limpo serializado: 31,450 bytes
[INFO] Taxa de compressão: 20.1%
[INFO] Arquivo processado com sucesso: HomeInsurance_Cleaned_15-12-2024_14-30-25.json

[INFO] Processando arquivo: LifeInsurance.json
[INFO] Arquivo lido: 98,230 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO] Limpeza concluída
[INFO] JSON limpo serializado: 19,650 bytes
[INFO] Taxa de compressão: 20.0%
[INFO] Arquivo processado com sucesso: LifeInsurance_Cleaned_15-12-2024_14-30-25.json

[INFO] Processamento concluído. Processados: 4, Erros: 0
Processamento concluído com sucesso!
```

## Cenário 6: Tratamento de Erros

### Comando (com arquivo JSON inválido)
```bash
dotnet run -- process --input-dir "C:\Configs\InvalidFiles" --verbose
```

### Resultado Esperado
```
JsonConfigurationExtractor
=========================

Iniciando processamento...
Diretório de entrada: C:\Configs\InvalidFiles
Diretório de saída: C:\Configs\InvalidFiles_Cleaned
Sufixo: _Cleaned
Modo verbose: True

[INFO] Encontrados 2 arquivo(s) JSON para processar
[INFO] Processando arquivo: ValidConfig.json
[INFO] Arquivo lido: 45,230 bytes
[INFO] JSON deserializado com sucesso
[INFO] Iniciando limpeza do JSON...
[INFO] Limpeza concluída
[INFO] JSON limpo serializado: 12,450 bytes
[INFO] Taxa de compressão: 27.5%
[INFO] Arquivo processado com sucesso: ValidConfig_Cleaned_15-12-2024_14-30-25.json

[INFO] Processando arquivo: InvalidConfig.json
[ERRO] Erro ao processar arquivo InvalidConfig.json: Erro ao deserializar JSON: Unexpected character encountered while parsing value: @. Path '', line 1, position 0.
[INFO] Processamento concluído. Processados: 1, Erros: 1
Processamento concluído com sucesso!
```

## Cenário 7: Ajuda e Comandos

### Comando de Ajuda
```bash
dotnet run -- --help
```

### Resultado Esperado
```
JsonConfigurationExtractor - Ferramenta para extrair dados essenciais de arquivos JSON de configuração

Usage:
  JsonConfigurationExtractor [command] [options]

Options:
  --version       Show version information
  -?, -h, --help  Show help and usage information

Commands:
  process     Processar arquivos JSON de configuração
  extract-db  Extrair configurações do banco de dados (funcionalidade futura)
```

### Comando de Ajuda Específico
```bash
dotnet run -- process --help
```

### Resultado Esperado
```
Processar arquivos JSON de configuração

Usage:
  JsonConfigurationExtractor process [options]

Options:
  --input-dir <input-dir>     Diretório contendo os arquivos JSON para processar
  --output-dir <output-dir>   Diretório de saída (padrão: input + '_Cleaned')
  --suffix <suffix>           Sufixo para arquivos de saída (padrão: '_Cleaned')
  --verbose                   Modo verbose para logs detalhados
  -?, -h, --help             Show help and usage information
```

## Cenário 8: Funcionalidade Futura

### Comando
```bash
dotnet run -- extract-db
```

### Resultado Esperado
```
Funcionalidade de extração do banco de dados será implementada em versões futuras.
Por enquanto, use o comando 'process' para trabalhar com arquivos JSON.
```

## Dicas de Uso

### 1. **Para Desenvolvimento**
- Use sempre `--verbose` para acompanhar o processamento
- Teste com arquivos pequenos primeiro
- Verifique a taxa de compressão para otimização

### 2. **Para Produção**
- Evite usar `--verbose` para melhor performance
- Monitore os logs de erro
- Use diretórios de saída específicos para organização

### 3. **Para Automação**
- Use scripts batch para processar múltiplos diretórios
- Configure agendamento de tarefas
- Integre com pipelines de CI/CD

### 4. **Para Troubleshooting**
- Verifique permissões de diretório
- Confirme que os arquivos são JSON válidos
- Use `--verbose` para diagnóstico detalhado
