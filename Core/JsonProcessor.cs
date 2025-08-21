using System.Diagnostics;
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
        var jsonFiles = inputDirectory.GetFiles("*.json", SearchOption.TopDirectoryOnly)
            .Where(f => !f.Name.StartsWith("test-", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        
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
                
                await ProcessSingleFileAsync(jsonFile, outputDirectory, suffix, verbose);
                
                processedCount++;
                _logger.LogInfo($"Arquivo processado com sucesso: {jsonFile.Name}");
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

    private async Task ProcessSingleFileAsync(FileInfo inputFile, DirectoryInfo outputDirectory, string suffix, bool verbose)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Log inicial do arquivo sendo processado
            Console.WriteLine($"🔄 Processando: {inputFile.FullName}");
            
            // Ler o arquivo
            var jsonContent = await File.ReadAllTextAsync(inputFile.FullName);
            
            // Deserializar e limpar JSON
            var jsonToken = _cleaner.DeserializeJson(jsonContent);
            var cleanedToken = _cleaner.CleanJson(jsonToken, false); // Sem verbose para reduzir logs
            var cleanedJson = _cleaner.SerializeJson(cleanedToken);

            // Criar diretório de saída se não existir
            outputDirectory.Create();

            // Gerar nome do arquivo de saída
            var outputFileName = GetOutputFileName(inputFile.Name, suffix);
            var outputFilePath = Path.Combine(outputDirectory.FullName, outputFileName);

            // Salvar arquivo
            await File.WriteAllTextAsync(outputFilePath, cleanedJson);
            
            // Log do arquivo resultante
            Console.WriteLine($"✅ Resultado: {outputFilePath}");
            
            // Calcular e mostrar taxa de compressão
            var originalSize = inputFile.Length;
            var processedSize = cleanedJson.Length;
            var compressionRatio = (double)(originalSize - processedSize) / originalSize * 100;
            Console.WriteLine($"📊 Compressão: {compressionRatio:F1}% ({originalSize:N0} → {processedSize:N0} bytes)");

            // Análise do arquivo ORIGINAL
            Console.WriteLine();
            Console.WriteLine("🔍 Analisando arquivo ORIGINAL...");
            var originalStats = _cleaner.AnalyzeExistingJsonFile(inputFile.FullName, false);
            
            // Análise do arquivo RESULTANTE
            Console.WriteLine("🔍 Analisando arquivo RESULTANTE...");
            var outputStats = _cleaner.AnalyzeExistingJsonFile(outputFilePath, false);
            
            // Comparação dos resultados
            Console.WriteLine();
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                              COMPARAÇÃO: ORIGINAL vs RESULTANTE            ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine($"📁 Arquivo: {inputFile.Name}");
            Console.WriteLine();
            Console.WriteLine("📊 CAMPOS ESSENCIAIS:");
            Console.WriteLine($"   🔑 'code':   {originalStats.totalCode,4} → {outputStats.totalCode,4} ({(outputStats.totalCode == originalStats.totalCode ? "✅" : "❌")})");
            Console.WriteLine($"   🔑 'text':   {originalStats.totalText,4} → {outputStats.totalText,4} ({(outputStats.totalText == originalStats.totalText ? "✅" : "❌")})");
            Console.WriteLine($"   🔑 'value':  {originalStats.totalValue,4} → {outputStats.totalValue,4} ({(outputStats.totalValue == originalStats.totalValue ? "✅" : "❌")})");
            Console.WriteLine($"   📈 TOTAL:    {originalStats.totalEssential,4} → {outputStats.totalEssential,4} ({(outputStats.totalEssential == originalStats.totalEssential ? "✅" : "❌")})");
            Console.WriteLine();
            
            // Verificar se há perda de campos
            var codeLost = originalStats.totalCode - outputStats.totalCode;
            var textLost = originalStats.totalText - outputStats.totalText;
            var valueLost = originalStats.totalValue - outputStats.totalValue;
            var totalLost = originalStats.totalEssential - outputStats.totalEssential;
            
            if (totalLost > 0)
            {
                Console.WriteLine("⚠️  CAMPOS PERDIDOS:");
                if (codeLost > 0) Console.WriteLine($"   ❌ 'code': {codeLost} campos perdidos");
                if (textLost > 0) Console.WriteLine($"   ❌ 'text': {textLost} campos perdidos");
                if (valueLost > 0) Console.WriteLine($"   ❌ 'value': {valueLost} campos perdidos");
                Console.WriteLine($"   ❌ Total: {totalLost} campos perdidos");
            }
            else
            {
                Console.WriteLine("✅ TODOS OS CAMPOS ESSENCIAIS FORAM PRESERVADOS!");
            }
            
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");

            stopwatch.Stop();
            Console.WriteLine($"⏱️  Tempo de processamento: {stopwatch.Elapsed.TotalSeconds:F2}s");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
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
