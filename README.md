# JsonConfigurationExtractor

Console application em C# (.NET 8+) para processar arquivos JSON de configuração de seeds, extraindo apenas os dados essenciais (`code`, `text`, `value`) e mantendo a hierarquia necessária.

## 🚀 Funcionalidades

### ✅ **Funcionalidade 1: Processamento e Limpeza de JSONs**
- **Comando**: `process` (CLI) ou "Processar arquivos JSON" (menu interativo)
- Processa arquivos JSON existentes em um diretório
- Remove campos desnecessários, mantendo apenas `code`, `text`, `value`
- Preserva a estrutura hierárquica necessária
- Gera arquivos limpos com sufixo `_Cleaned` + timestamp brasileiro
- Implementa algoritmo de duas fases: esvaziar conteúdo não-essencial + remover containers vazios

### ✅ **Funcionalidade 2: Extração de JSONs do Banco de Dados**
- **Comando**: `extract-db` (CLI) ou "Extrair configurações do banco de dados" (menu interativo)
- Conecta ao Azure SQL Server
- Executa query SQL para extrair configurações
- Salva arquivos JSON com nomes baseados em `o.Code`
- Expande automaticamente JSONs minificados para formatação legível
- Implementa duas fases: extração + expansão automática

## 🏗️ Estrutura do Projeto

```
JsonConfigurationExtractor/
├── Core/
│   └── JsonProcessor.cs          # Processamento principal de arquivos
├── Services/
│   ├── JsonCleaner.cs            # Lógica de limpeza e otimização
│   └── DatabaseExtractor.cs      # Extração de JSONs do banco de dados
├── Models/
│   └── AppSettings.cs            # Configurações da aplicação
├── Program.cs                     # Ponto de entrada e menu interativo
├── appsettings.json              # Configurações do banco de dados
├── appsettings.example.json      # Exemplo de configuração
└── README.md                     # Documentação
```

## 🚀 Como Usar

### **Execução com Menu Interativo**
```bash
dotnet run
```
Aparecerá um menu com as opções:
1. **Processar arquivos JSON** - Limpa e otimiza JSONs existentes
2. **Extrair configurações do banco de dados** - Baixa JSONs do Azure SQL Server

### **Execução Direta via Linha de Comando**

#### **Funcionalidade 1: Processamento de JSONs**
```bash
dotnet run -- process --input-dir "C:\caminho\para\jsons" --output-dir "C:\saida" --verbose
```

**Parâmetros:**
- `--input-dir`: Diretório com arquivos JSON para processar (obrigatório)
- `--output-dir`: Diretório de saída (opcional, padrão: input + "_Cleaned")
- `--verbose`: Modo verbose para logs detalhados (opcional)

#### **Funcionalidade 2: Extração do Banco de Dados**
```bash
dotnet run -- extract-db --output-dir "C:\saida" --verbose
```

**Parâmetros:**
- `--output-dir`: Diretório de saída para os arquivos JSON extraídos (obrigatório)
- `--connection-string`: Connection string do banco (opcional, usa appsettings.json se não fornecido)
- `--verbose`: Modo verbose para logs detalhados (opcional)

## ⚙️ Configuração

### **Connection String do Banco de Dados**
Crie um arquivo `appsettings.json` baseado no `appsettings.example.json`:

```json
{
  "DatabaseConnection": {
    "ConnectionString": "Server=seu-azure-sql-server.database.windows.net;Database=sua-database;User Id=seu-usuario;Password=sua-senha;TrustServerCertificate=true;"
  }
}
```

## 🔧 Algoritmo de Limpeza

### **Fase 1: Esvaziamento de Conteúdo Não-Essencial**
- Recursivamente percorre objetos e arrays
- Remove campos que não são `code`, `text`, `value`
- Preserva estruturas hierárquicas que contêm campos essenciais
- Esvazia arrays de valores primitivos não-essenciais

### **Fase 2: Remoção de Containers Vazios**
- Remove arrays vazios `[]`
- Remove objetos vazios `{}`
- Mantém apenas estruturas com conteúdo essencial

## 📊 Exemplos de Uso Avançado

### **Processamento em Lote com Timestamp**
```bash
dotnet run -- process --input-dir "C:\configs" --output-dir "C:\configs_limpas" --verbose
```
**Resultado**: Arquivos com sufixo `_Cleaned_21-08-2025_15-22-37.json`

### **Extração do Banco com Expansão Automática**
```bash
dotnet run -- extract-db --output-dir "C:\configs_banco" --verbose
```
**Resultado**: JSONs extraídos e automaticamente expandidos para formatação legível

## 🎯 Campos Essenciais

Por padrão, a aplicação preserva os seguintes campos:
- `code`: Códigos de identificação
- `text`: Textos e descrições
- `value`: Valores e respostas

**Configurável**: Os campos essenciais podem ser modificados no código fonte em `Services/JsonCleaner.cs`.

## 📈 Estatísticas de Processamento

A aplicação fornece estatísticas detalhadas:
- **Compressão**: Percentual de redução de tamanho
- **Campos preservados**: Contagem de `code`, `text`, `value`
- **Tempo de processamento**: Performance de cada arquivo
- **Verificação de integridade**: Comparação original vs. resultado

## 🚫 Arquivos Ignorados

Os seguintes arquivos/diretórios são ignorados pelo Git:
- `appsettings.json` (dados sensíveis)
- `Testes/` (diretórios de teste)
- `RiskAnalysisConfiguration/` (configurações extraídas do banco)
- `RiskAnalysisConfiguration_*/` (configurações processadas)

## 🔍 Análise de Arquivos

### **Comando de Análise**
```bash
dotnet run -- analyze --input-file "caminho/para/arquivo.json"
```
Analisa um arquivo JSON existente e conta os campos essenciais sem modificá-lo.

## 📝 Logs e Monitoramento

- **Logs estruturados** com níveis de informação
- **Modo verbose** para debug detalhado
- **Tratamento de erros** robusto
- **Progresso em tempo real** durante processamento

## 🏆 Resultados Esperados

### **Preservação de Dados**
- **100% dos campos essenciais** preservados
- **Estrutura hierárquica** mantida
- **Tipos de dados** preservados

### **Otimização**
- **60-70% de compressão** típica
- **Remoção de campos desnecessários**
- **JSONs limpos e utilizáveis**

## 🤝 Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 🆘 Suporte

Para dúvidas ou problemas:
1. Verifique a documentação
2. Execute com `--verbose` para logs detalhados
3. Abra uma issue no repositório

---

**Desenvolvido com ❤️ para otimização de configurações JSON**