using System.CommandLine;
using JsonConfigurationExtractor.Core;
using JsonConfigurationExtractor.Services;
using JsonConfigurationExtractor.Models;
using Microsoft.Extensions.Configuration;

namespace JsonConfigurationExtractor;

class Program
{
    static async Task<int> Main(string[] args)
    {
        // Carregar configurações
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var appSettings = new AppSettings();
        configuration.Bind(appSettings);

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

        // Comando para extrair do banco de dados
        var extractDbCommand = new Command("extract-db", "Extrair configurações JSON do banco de dados Azure SQL Server");
        
        var dbOutputDirOption = new Option<DirectoryInfo>(
            "--output-dir",
            "Diretório de saída para os arquivos JSON extraídos")
        { IsRequired = true };
        
        var dbConnectionStringOption = new Option<string>(
            "--connection-string",
            "Connection string do banco de dados (opcional, usa appsettings.json se não fornecido)");
        
        var dbVerboseOption = new Option<bool>(
            "--verbose",
            "Modo verbose para logs detalhados");

        extractDbCommand.AddOption(dbOutputDirOption);
        extractDbCommand.AddOption(dbConnectionStringOption);
        extractDbCommand.AddOption(dbVerboseOption);

        extractDbCommand.SetHandler(async (outputDir, connectionString, verbose) =>
        {
            var logger = new ConsoleLogger();
            
            // Usar connection string fornecida ou do appsettings.json
            var finalConnectionString = connectionString ?? appSettings.DatabaseConnection.ConnectionString;
            
            if (string.IsNullOrEmpty(finalConnectionString))
            {
                Console.WriteLine("❌ Connection string não fornecida e não encontrada em appsettings.json");
                Console.WriteLine("Configure a connection string em appsettings.json ou use --connection-string");
                Environment.Exit(1);
            }

            try
            {
                var extractor = new DatabaseExtractor(finalConnectionString, logger);
                
                // Testar conexão primeiro
                Console.WriteLine("🔍 Testando conexão com banco de dados...");
                var connectionOk = await extractor.TestConnectionAsync();
                
                if (!connectionOk)
                {
                    Console.WriteLine("❌ Falha na conexão com banco de dados. Verifique a connection string.");
                    Environment.Exit(1);
                }

                Console.WriteLine($"📁 Diretório de saída: {outputDir.FullName}");
                Console.WriteLine("🚀 Iniciando extração de configurações...");
                Console.WriteLine();

                await extractor.ExtractConfigurationsAsync(outputDir.FullName);
                
                Console.WriteLine();
                Console.WriteLine("✅ Extração concluída com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro durante a extração: {ex.Message}");
                if (verbose)
                {
                    Console.WriteLine($"Detalhes: {ex}");
                }
                Environment.Exit(1);
            }
        }, dbOutputDirOption, dbConnectionStringOption, dbVerboseOption);

        var analyzeCommand = new Command("analyze", "Analisar arquivo JSON existente e contar campos essenciais");
        var analyzeFileOption = new Option<FileInfo>(
            "--file",
            "Arquivo JSON para analisar")
        { IsRequired = true };
        
        var analyzeVerboseOption = new Option<bool>(
            "--verbose",
            "Modo verbose para logs detalhados");

        analyzeCommand.AddOption(analyzeFileOption);
        analyzeCommand.AddOption(analyzeVerboseOption);

        analyzeCommand.SetHandler(async (file, verbose) =>
        {
            if (!file.Exists)
            {
                Console.WriteLine($"❌ Arquivo não encontrado: {file.FullName}");
                Environment.Exit(1);
            }

            var cleaner = new JsonCleaner();
            var stats = cleaner.AnalyzeExistingJsonFile(file.FullName, verbose);
            
            Console.WriteLine();
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                              RESUMO DA ANÁLISE                             ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine($"📁 Arquivo: {file.Name}");
            Console.WriteLine();
            Console.WriteLine("🔑 Campos essenciais: code, text, value");
            Console.WriteLine();
            Console.WriteLine($"📊 Quantidade de 'code': {stats.totalCode}");
            Console.WriteLine($"📊 Quantidade de 'text': {stats.totalText}");
            Console.WriteLine($"📊 Quantidade de 'value': {stats.totalValue}");
            Console.WriteLine();
            Console.WriteLine($"📈 Total de campos essenciais: {stats.totalEssential}");
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        }, analyzeFileOption, analyzeVerboseOption);

        rootCommand.AddCommand(processCommand);
        rootCommand.AddCommand(extractDbCommand);
        rootCommand.AddCommand(analyzeCommand);

        // Se nenhum comando for especificado, mostrar menu interativo
        if (args.Length == 0)
        {
            return await ShowInteractiveMenuAsync();
        }

        return await rootCommand.InvokeAsync(args);
    }

    private static async Task<int> ShowInteractiveMenuAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                        JsonConfigurationExtractor                           ║");
            Console.WriteLine("║                    Ferramenta de Extração de JSON                           ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                                              ║");
            Console.WriteLine("║  [1] Processar arquivos JSON de configuração                                ║");
            Console.WriteLine("║  [2] Extrair configurações do banco de dados                                ║");
            Console.WriteLine("║  [3] Sobre o projeto                                                        ║");
            Console.WriteLine("║  [0] Sair                                                                   ║");
            Console.WriteLine("║                                                                              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.Write("Escolha uma opção: ");

            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    await ProcessJsonFilesInteractivelyAsync();
                    break;
                case "2":
                    await ExtractFromDatabaseInteractivelyAsync();
                    break;
                case "3":
                    ShowAboutInfo();
                    break;
                case "0":
                    Console.WriteLine("Saindo...");
                    return 0;
                default:
                    Console.WriteLine("Opção inválida. Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static async Task ProcessJsonFilesInteractivelyAsync()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                        Processamento de Arquivos JSON                        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // Solicitar diretório de entrada
        string inputDirPath;
        do
        {
            Console.Write("📁 Diretório de entrada (com arquivos JSON): ");
            inputDirPath = Console.ReadLine()?.Trim() ?? "";
            
            if (string.IsNullOrEmpty(inputDirPath))
            {
                Console.WriteLine("❌ Diretório não pode ser vazio!");
                continue;
            }

            if (!Directory.Exists(inputDirPath))
            {
                Console.WriteLine("❌ Diretório não encontrado!");
                continue;
            }

            var jsonFiles = Directory.GetFiles(inputDirPath, "*.json");
            if (jsonFiles.Length == 0)
            {
                Console.WriteLine("❌ Nenhum arquivo JSON encontrado no diretório!");
                continue;
            }

            Console.WriteLine($"✅ Encontrados {jsonFiles.Length} arquivo(s) JSON");
            break;
        } while (true);

        // Solicitar diretório de saída
        Console.Write("📁 Diretório de saída (deixe vazio para usar padrão): ");
        var outputDirPath = Console.ReadLine()?.Trim();
        
        // Solicitar sufixo
        Console.Write("🏷️  Sufixo dos arquivos (deixe vazio para usar '_Cleaned'): ");
        var suffix = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(suffix))
            suffix = "_Cleaned";

        // Solicitar modo verbose
        Console.Write("🔍 Modo verbose? (s/n, padrão: n): ");
        var verboseChoice = Console.ReadLine()?.Trim().ToLower();
        var verbose = verboseChoice == "s" || verboseChoice == "sim";

        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                              Resumo da Operação                            ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine($"📁 Entrada: {inputDirPath}");
        Console.WriteLine($"📁 Saída: {outputDirPath ?? $"{inputDirPath}{suffix}"}");
        Console.WriteLine($"🏷️  Sufixo: {suffix}");
        Console.WriteLine($"🔍 Verbose: {(verbose ? "Sim" : "Não")}");
        Console.WriteLine();

        Console.Write("Confirma a operação? (s/n): ");
        var confirm = Console.ReadLine()?.Trim().ToLower();
        if (confirm != "s" && confirm != "sim")
        {
            Console.WriteLine("Operação cancelada. Pressione qualquer tecla para continuar...");
            Console.ReadKey();
            return;
        }

        try
        {
            var processor = new JsonProcessor();
            var inputDirectory = new DirectoryInfo(inputDirPath);
            var outputDirectory = string.IsNullOrEmpty(outputDirPath) 
                ? new DirectoryInfo($"{inputDirPath}{suffix}")
                : new DirectoryInfo(outputDirPath);

            Console.WriteLine();
            Console.WriteLine("🚀 Iniciando processamento...");
            Console.WriteLine();

            await processor.ProcessDirectoryAsync(inputDirectory, outputDirectory, suffix, verbose);
            
            Console.WriteLine();
            Console.WriteLine("✅ Processamento concluído com sucesso!");
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"❌ Erro durante o processamento: {ex.Message}");
            if (verbose)
            {
                Console.WriteLine($"Detalhes: {ex}");
            }
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    private static async Task ExtractFromDatabaseInteractivelyAsync()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    Extração de Configurações do Banco                        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // Carregar configurações
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var appSettings = new AppSettings();
        configuration.Bind(appSettings);

        // Solicitar diretório de saída
        string outputDirPath;
        do
        {
            Console.Write("📁 Diretório de saída para os arquivos JSON: ");
            outputDirPath = Console.ReadLine()?.Trim() ?? "";
            
            if (string.IsNullOrEmpty(outputDirPath))
            {
                Console.WriteLine("❌ Diretório não pode ser vazio!");
                continue;
            }

            break;
        } while (true);

        // Verificar connection string
        string connectionString = appSettings.DatabaseConnection.ConnectionString;
        
        if (string.IsNullOrEmpty(connectionString))
        {
            Console.WriteLine("⚠️  Connection string não encontrada em appsettings.json");
            Console.Write("🔗 Digite a connection string do banco de dados: ");
            connectionString = Console.ReadLine()?.Trim() ?? "";
            
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("❌ Connection string não pode ser vazia!");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                return;
            }
        }
        else
        {
            Console.WriteLine("✅ Connection string carregada de appsettings.json");
            Console.Write("🔗 Deseja usar uma connection string diferente? (s/n, padrão: n): ");
            var useDifferent = Console.ReadLine()?.Trim().ToLower();
            
            if (useDifferent == "s" || useDifferent == "sim")
            {
                Console.Write("🔗 Digite a nova connection string: ");
                connectionString = Console.ReadLine()?.Trim() ?? connectionString;
            }
        }

        // Solicitar modo verbose
        Console.Write("🔍 Modo verbose? (s/n, padrão: n): ");
        var verboseChoice = Console.ReadLine()?.Trim().ToLower();
        var verbose = verboseChoice == "s" || verboseChoice == "sim";

        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                              Resumo da Operação                            ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine($"📁 Diretório de saída: {outputDirPath}");
        Console.WriteLine($"🔗 Connection string: {(connectionString.Length > 50 ? connectionString.Substring(0, 50) + "..." : connectionString)}");
        Console.WriteLine($"🔍 Verbose: {(verbose ? "Sim" : "Não")}");
        Console.WriteLine();

        Console.Write("Confirma a operação? (s/n): ");
        var confirm = Console.ReadLine()?.Trim().ToLower();
        if (confirm != "s" && confirm != "sim")
        {
            Console.WriteLine("Operação cancelada. Pressione qualquer tecla para continuar...");
            Console.ReadKey();
            return;
        }

        try
        {
            var logger = new ConsoleLogger();
            var extractor = new DatabaseExtractor(connectionString, logger);

            Console.WriteLine();
            Console.WriteLine("🔍 Testando conexão com banco de dados...");
            var connectionOk = await extractor.TestConnectionAsync();
            
            if (!connectionOk)
            {
                Console.WriteLine("❌ Falha na conexão com banco de dados. Verifique a connection string.");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("🚀 Iniciando extração de configurações...");
            Console.WriteLine();

            await extractor.ExtractConfigurationsAsync(outputDirPath);
            
            Console.WriteLine();
            Console.WriteLine("✅ Extração concluída com sucesso!");
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro durante a extração: {ex.Message}");
            if (verbose)
            {
                Console.WriteLine($"Detalhes: {ex}");
            }
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    private static void ShowAboutInfo()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                              Sobre o Projeto                               ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("🎯 JsonConfigurationExtractor");
        Console.WriteLine("    Console application em C# para extrair dados essenciais de arquivos JSON");
        Console.WriteLine("    de configuração de seeds.");
        Console.WriteLine();
        Console.WriteLine("✨ Funcionalidades:");
        Console.WriteLine("   • Processamento recursivo de JSON com profundidade ilimitada");
        Console.WriteLine("   • Extração seletiva de campos essenciais (code, text, value)");
        Console.WriteLine("   • Processamento em lote de múltiplos arquivos");
        Console.WriteLine("   • Preservação da hierarquia necessária");
        Console.WriteLine("   • Interface de linha de comando e menu interativo");
        Console.WriteLine();
        Console.WriteLine("🛠️  Tecnologias:");
        Console.WriteLine("   • .NET 8.0");
        Console.WriteLine("   • C# moderno com padrões assíncronos");
        Console.WriteLine("   • System.CommandLine para CLI");
        Console.WriteLine("   • Newtonsoft.Json para processamento");
        Console.WriteLine();
        Console.WriteLine("📊 Performance:");
        Console.WriteLine("   • Taxa de compressão típica: 20-50%");
        Console.WriteLine("   • Processamento eficiente de arquivos grandes");
        Console.WriteLine("   • Logs detalhados e estatísticas");
        Console.WriteLine();
        Console.WriteLine("🔗 GitHub: https://github.com/eliumoraes/JsonConfigurationExtractor");
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}
