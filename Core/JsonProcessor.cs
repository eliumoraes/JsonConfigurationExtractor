using JsonConfigurationExtractor.Services;
using JsonConfigurationExtractor.Models;

namespace JsonConfigurationExtractor.Core;

public class JsonProcessor
{
    private readonly JsonCleaner _cleaner;
    private readonly ILogger _logger;

    public JsonProcessor()
    {
        _cleaner = new JsonCleaner();
        _logger = new ConsoleLogger();
    }

    public async Task ProcessDirectoryAsync(DirectoryInfo inputDirectory, DirectoryInfo outputDirectory, string suffix, bool verbose)
    {
        if (!inputDirectory.Exists)
        {
            throw new DirectoryNotFoundException($"Diretório de entrada não encontrado: {inputDirectory.FullName}");
        }

        // Criar diretório de saída se não existir
        if (!outputDirectory.Exists)
        {
            outputDirectory.Create();
            _logger.LogInfo($"Diretório de saída criado: {outputDirectory.FullName}");
        }

        // Buscar todos os arquivos JSON no diretório de entrada
        var jsonFiles = inputDirectory.GetFiles("*.json", SearchOption.TopDirectoryOnly);
        
        if (!jsonFiles.Any())
        {
            _logger.LogWarning($"Nenhum arquivo JSON encontrado no diretório: {inputDirectory.FullName}");
            return;
        }

        _logger.LogInfo($"Encontrados {jsonFiles.Length} arquivo(s) JSON para processar");

        var processedCount = 0;
        var errorCount = 0;

        foreach (var jsonFile in jsonFiles)
        {
            try
            {
                _logger.LogInfo($"Processando arquivo: {jsonFile.Name}");
                
                var outputFileName = GetOutputFileName(jsonFile.Name, suffix);
                var outputFilePath = Path.Combine(outputDirectory.FullName, outputFileName);

                await ProcessSingleFileAsync(jsonFile, outputFilePath, verbose);
                
                processedCount++;
                _logger.LogInfo($"Arquivo processado com sucesso: {outputFileName}");
            }
            catch (Exception ex)
            {
                errorCount++;
                _logger.LogError($"Erro ao processar arquivo {jsonFile.Name}: {ex.Message}");
                if (verbose)
                {
                    _logger.LogError($"Detalhes: {ex}");
                }
            }
        }

        _logger.LogInfo($"Processamento concluído. Processados: {processedCount}, Erros: {errorCount}");
    }

    private async Task ProcessSingleFileAsync(FileInfo inputFile, string outputFilePath, bool verbose)
    {
        try
        {
            // Ler o arquivo JSON
            var jsonContent = await File.ReadAllTextAsync(inputFile.FullName);
            
            if (verbose)
            {
                _logger.LogInfo($"Arquivo lido: {inputFile.Length:N0} bytes");
            }

            // Deserializar o JSON
            var jsonObject = _cleaner.DeserializeJson(jsonContent);
            
            if (verbose)
            {
                _logger.LogInfo("JSON deserializado com sucesso");
            }

            // Limpar o JSON mantendo apenas os campos essenciais
            var cleanedJson = _cleaner.CleanJson(jsonObject, verbose);
            
            if (verbose)
            {
                _logger.LogInfo("JSON limpo com sucesso");
            }

            // Serializar o JSON limpo
            var cleanedContent = _cleaner.SerializeJson(cleanedJson);
            
            if (verbose)
            {
                _logger.LogInfo($"JSON limpo serializado: {cleanedContent.Length:N0} bytes");
            }

            // Salvar o arquivo de saída
            await File.WriteAllTextAsync(outputFilePath, cleanedContent);
            
            if (verbose)
            {
                var compressionRatio = (double)cleanedContent.Length / inputFile.Length * 100;
                _logger.LogInfo($"Taxa de compressão: {compressionRatio:F1}%");
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Erro ao processar arquivo {inputFile.Name}: {ex.Message}", ex);
        }
    }

    private string GetOutputFileName(string inputFileName, string suffix)
    {
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputFileName);
        var extension = Path.GetExtension(inputFileName);
        var timestamp = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
        
        return $"{fileNameWithoutExtension}{suffix}_{timestamp}{extension}";
    }
}
