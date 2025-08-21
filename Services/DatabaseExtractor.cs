using System;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JsonConfigurationExtractor.Services;

public class DatabaseExtractor
{
    private readonly string _connectionString;
    private readonly ILogger _logger;

    public DatabaseExtractor(string connectionString, ILogger logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    /// <summary>
    /// Extrai configurações JSON do banco de dados e salva em arquivos
    /// </summary>
    public async Task ExtractConfigurationsAsync(string outputDirectory)
    {
        try
        {
            _logger.LogInfo($"Iniciando extração de configurações do banco de dados...");
            _logger.LogInfo($"Diretório de saída: {outputDirectory}");

            // Criar diretório se não existir
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
                _logger.LogInfo($"Diretório criado: {outputDirectory}");
            }

            // Query para extrair as configurações
            var query = @"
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
                ORDER BY o.Code, oc.Version DESC, rac.Version DESC;";

            var extractedCount = 0;
            var errorCount = 0;

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                _logger.LogInfo("Conexão com banco de dados estabelecida");

                using (var command = new SqlCommand(query, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        try
                        {
                            var fileName = reader.GetString(0);
                            var fileContent = reader.GetString(1);

                            // Adicionar extensão .json se não existir
                            if (!fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                            {
                                fileName += ".json";
                            }

                            var filePath = Path.Combine(outputDirectory, fileName);

                            // Deletar arquivo se já existir
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                                _logger.LogInfo($"Arquivo existente deletado: {fileName}");
                            }

                            // Salvar conteúdo minificado
                            await File.WriteAllTextAsync(filePath, fileContent);

                            // Expandir JSON para formatação legível
                            var jsonToken = JToken.Parse(fileContent);
                            var formattedJson = JsonConvert.SerializeObject(jsonToken, Formatting.Indented);
                            await File.WriteAllTextAsync(filePath, formattedJson);

                            extractedCount++;
                            _logger.LogInfo($"Arquivo extraído: {fileName}");
                        }
                        catch (Exception ex)
                        {
                            errorCount++;
                            _logger.LogError($"Erro ao processar arquivo: {ex.Message}");
                        }
                    }
                }
            }

            _logger.LogInfo($"Extração concluída. Arquivos extraídos: {extractedCount}, Erros: {errorCount}");
            
            // FASE 2: Expandir todos os arquivos JSON extraídos
            _logger.LogInfo("Iniciando Fase 2: Expansão dos arquivos JSON...");
            await ExpandAllJsonFilesAsync(outputDirectory);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erro durante a extração: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Expande todos os arquivos JSON no diretório especificado (formatação legível)
    /// </summary>
    public async Task ExpandAllJsonFilesAsync(string directoryPath)
    {
        try
        {
            _logger.LogInfo($"Iniciando expansão de arquivos JSON em: {directoryPath}");
            
            if (!Directory.Exists(directoryPath))
            {
                _logger.LogError($"Diretório não encontrado: {directoryPath}");
                return;
            }

            var jsonFiles = Directory.GetFiles(directoryPath, "*.json");
            if (jsonFiles.Length == 0)
            {
                _logger.LogInfo("Nenhum arquivo JSON encontrado para expandir");
                return;
            }

            _logger.LogInfo($"Encontrados {jsonFiles.Length} arquivo(s) JSON para expandir");

            var expandedCount = 0;
            var errorCount = 0;

            foreach (var filePath in jsonFiles)
            {
                try
                {
                    var fileName = Path.GetFileName(filePath);
                    _logger.LogInfo($"Expandindo arquivo: {fileName}");

                    // Ler o conteúdo atual
                    var jsonContent = await File.ReadAllTextAsync(filePath);
                    
                    // Parse e re-serializar com formatação
                    var jsonToken = JToken.Parse(jsonContent);
                    var formattedJson = JsonConvert.SerializeObject(jsonToken, Formatting.Indented);
                    
                    // Salvar o arquivo expandido
                    await File.WriteAllTextAsync(filePath, formattedJson);
                    
                    expandedCount++;
                    _logger.LogInfo($"✅ Arquivo expandido: {fileName}");
                }
                catch (Exception ex)
                {
                    errorCount++;
                    _logger.LogError($"❌ Erro ao expandir arquivo {Path.GetFileName(filePath)}: {ex.Message}");
                }
            }

            _logger.LogInfo($"Expansão concluída. Arquivos expandidos: {expandedCount}, Erros: {errorCount}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erro durante a expansão: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Testa a conexão com o banco de dados
    /// </summary>
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                _logger.LogInfo("✅ Conexão com banco de dados testada com sucesso");
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"❌ Erro ao conectar com banco de dados: {ex.Message}");
            return false;
        }
    }
}
