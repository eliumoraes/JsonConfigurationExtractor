using System.CommandLine;
using JsonConfigurationExtractor.Core;
using JsonConfigurationExtractor.Services;

namespace JsonConfigurationExtractor;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var rootCommand = new RootCommand("JsonConfigurationExtractor - Ferramenta para extrair dados essenciais de arquivos JSON de configuração");

        // Comando para processar arquivos JSON
        var processCommand = new Command("process", "Processar arquivos JSON de configuração");
        
        var inputDirOption = new Option<DirectoryInfo>(
            "--input-dir",
            "Diretório contendo os arquivos JSON para processar")
        { IsRequired = true };
        
        var outputDirOption = new Option<DirectoryInfo>(
            "--output-dir",
            "Diretório de saída (padrão: input + '_Cleaned')");
        
        var suffixOption = new Option<string>(
            "--suffix",
            getDefaultValue: () => "_Cleaned",
            "Sufixo para arquivos de saída (padrão: '_Cleaned')");
        
        var verboseOption = new Option<bool>(
            "--verbose",
            "Modo verbose para logs detalhados");

        processCommand.AddOption(inputDirOption);
        processCommand.AddOption(outputDirOption);
        processCommand.AddOption(suffixOption);
        processCommand.AddOption(verboseOption);

        processCommand.SetHandler(async (inputDir, outputDir, suffix, verbose) =>
        {
            var processor = new JsonProcessor();
            var outputDirectory = outputDir ?? new DirectoryInfo($"{inputDir.FullName}{suffix}");
            
            Console.WriteLine($"Iniciando processamento...");
            Console.WriteLine($"Diretório de entrada: {inputDir.FullName}");
            Console.WriteLine($"Diretório de saída: {outputDirectory.FullName}");
            Console.WriteLine($"Sufixo: {suffix}");
            Console.WriteLine($"Modo verbose: {verbose}");
            Console.WriteLine();

            try
            {
                await processor.ProcessDirectoryAsync(inputDir, outputDirectory, suffix, verbose);
                Console.WriteLine("Processamento concluído com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro durante o processamento: {ex.Message}");
                if (verbose)
                {
                    Console.WriteLine($"Detalhes: {ex}");
                }
                Environment.Exit(1);
            }
        }, inputDirOption, outputDirOption, suffixOption, verboseOption);

        // Comando para extrair do banco de dados (placeholder para implementação futura)
        var extractDbCommand = new Command("extract-db", "Extrair configurações do banco de dados (funcionalidade futura)");
        extractDbCommand.SetHandler(() =>
        {
            Console.WriteLine("Funcionalidade de extração do banco de dados será implementada em versões futuras.");
            Console.WriteLine("Por enquanto, use o comando 'process' para trabalhar com arquivos JSON.");
        });

        rootCommand.AddCommand(processCommand);
        rootCommand.AddCommand(extractDbCommand);

        // Se nenhum comando for especificado, mostrar ajuda
        if (args.Length == 0)
        {
            Console.WriteLine("JsonConfigurationExtractor");
            Console.WriteLine("=========================");
            Console.WriteLine();
            Console.WriteLine("Use um dos comandos disponíveis:");
            Console.WriteLine("  process     - Processar arquivos JSON de configuração");
            Console.WriteLine("  extract-db  - Extrair configurações do banco de dados (futuro)");
            Console.WriteLine();
            Console.WriteLine("Use --help para mais informações sobre cada comando.");
            Console.WriteLine();
            Console.WriteLine("Exemplo de uso:");
            Console.WriteLine("  dotnet run -- process --input-dir C:\\Configs --verbose");
            Console.WriteLine("  dotnet run -- process --input-dir C:\\Configs --output-dir C:\\Output --suffix _Extracted");
            return 0;
        }

        return await rootCommand.InvokeAsync(args);
    }
}
