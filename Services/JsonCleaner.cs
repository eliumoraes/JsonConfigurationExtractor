using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JsonConfigurationExtractor.Services;

public class JsonCleaner
{
    // CONSTANTES CONFIGURÁVEIS
    private static readonly string[] ESSENTIAL_FIELD_NAMES = { "code", "text", "value" };
    
    private readonly HashSet<string> _essentialFields = new(ESSENTIAL_FIELD_NAMES, StringComparer.Ordinal);

    public JToken DeserializeJson(string jsonContent)
    {
        try
        {
            return JToken.Parse(jsonContent) ?? throw new InvalidOperationException("JSON parse retornou null");
        }
        catch (JsonReaderException ex)
        {
            throw new InvalidOperationException($"Erro ao deserializar JSON: {ex.Message}", ex);
        }
    }

    public JToken CleanJson(JToken jsonToken, bool verbose = false)
    {
        if (verbose)
        {
            Console.WriteLine("Iniciando limpeza do JSON...");
        }

        // PRIMEIRA PASSAGEM: Manter apenas campos essenciais, esvaziar arrays e objetos recursivamente
        var cleanedToken = CleanTokenRecursively(jsonToken, verbose);
        
        if (verbose)
        {
            Console.WriteLine("Primeira passagem concluída");
        }

        // PRIMEIRA ANÁLISE: Arquivo com arrays/objetos vazios
        if (verbose)
        {
            Console.WriteLine();
            Console.WriteLine("🔍 PRIMEIRA ANÁLISE: Arquivo com arrays/objetos vazios");
            var firstStats = AnalyzeJsonToken(cleanedToken, verbose);
            Console.WriteLine($"📊 Campos 'code': {firstStats.totalCode}");
            Console.WriteLine($"📊 Campos 'text': {firstStats.totalText}");
            Console.WriteLine($"📊 Campos 'value': {firstStats.totalValue}");
            Console.WriteLine($"📈 Total: {firstStats.totalEssential}");
        }

        // SEGUNDA PASSAGEM: Remover arrays vazios [] e objetos vazios {}
        var finalToken = RemoveEmptyStructures(cleanedToken, verbose);
        
        if (verbose)
        {
            Console.WriteLine("Segunda passagem concluída");
        }

        // SEGUNDA ANÁLISE: Arquivo limpo (sem arrays/objetos vazios)
        if (verbose)
        {
            Console.WriteLine();
            Console.WriteLine("🔍 SEGUNDA ANÁLISE: Arquivo limpo (sem arrays/objetos vazios)");
            var finalStats = AnalyzeJsonToken(finalToken, verbose);
            Console.WriteLine($"📊 Campos 'code': {finalStats.totalCode}");
            Console.WriteLine($"📊 Campos 'text': {finalStats.totalText}");
            Console.WriteLine($"📊 Campos 'value': {finalStats.totalValue}");
            Console.WriteLine($"📈 Total: {finalStats.totalEssential}");
        }

        return finalToken;
    }

    public string SerializeJson(JToken jsonToken)
    {
        try
        {
            return JsonConvert.SerializeObject(jsonToken, Formatting.Indented);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Erro ao serializar JSON: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// NOVA LÓGICA SIMPLIFICADA:
    /// 1. Para objetos: manter apenas campos essenciais e arrays
    /// 2. Para arrays: processar cada item recursivamente
    /// 3. Para outros tipos: manter como está
    /// </summary>
    private JToken CleanTokenRecursively(JToken token, bool verbose)
    {
        if (token == null)
            return token;

        switch (token.Type)
        {
            case JTokenType.Object:
                return CleanJObject((JObject)token, verbose);
            
            case JTokenType.Array:
                return CleanJArray((JArray)token, verbose);
            
            default:
                return token;
        }
    }

    /// <summary>
    /// NOVA LÓGICA: Manter apenas campos essenciais e arrays
    /// </summary>
    private JObject CleanJObject(JObject jObject, bool verbose)
    {
        var cleanedObject = new JObject();
        
        foreach (var property in jObject.Properties())
        {
            var propertyName = property.Name;
            var propertyValue = property.Value;

            // REGRA 1: Manter campos essenciais (sempre)
            if (_essentialFields.Contains(propertyName))
            {
                cleanedObject[propertyName] = propertyValue;
                if (verbose)
                {
                    Console.WriteLine($"  Campo essencial mantido: {propertyName}");
                }
                continue;
            }

            // REGRA 2: Para arrays, processar recursivamente (esvaziar de dentro)
            if (propertyValue is JArray)
            {
                var cleanedArray = CleanJArray((JArray)propertyValue, verbose);
                // Só adicionar se o array não ficou vazio após a limpeza
                if (cleanedArray.Count > 0)
                {
                    cleanedObject[propertyName] = cleanedArray;
                    if (verbose)
                    {
                        Console.WriteLine($"  Array processado e mantido: {propertyName}");
                    }
                }
                else if (verbose)
                {
                    Console.WriteLine($"  Array ficou vazio e foi removido: {propertyName}");
                }
                continue;
            }
            
            // REGRA 3: Para objetos filhos, processar recursivamente (esvaziar de dentro)
            if (propertyValue is JObject)
            {
                var cleanedChild = CleanJObject((JObject)propertyValue, verbose);
                // IMPORTANTE: Verificar se o objeto filho tem campos essenciais APÓS a limpeza
                var hasEssential = HasEssentialFields(cleanedChild);
                if (verbose)
                {
                    Console.WriteLine($"  Verificando objeto filho: {propertyName} - HasEssentialFields: {hasEssential}");
                    if (cleanedChild is JObject obj)
                    {
                        Console.WriteLine($"    Propriedades após limpeza: {obj.Properties().Count()}");
                        foreach (var prop in obj.Properties().Take(3))
                        {
                            Console.WriteLine($"      - {prop.Name}: {prop.Value.Type}");
                        }
                    }
                }
                
                if (hasEssential)
                {
                    cleanedObject[propertyName] = cleanedChild;
                    if (verbose)
                    {
                        Console.WriteLine($"  Objeto filho processado e mantido: {propertyName}");
                    }
                }
                else 
                {
                    if (verbose)
                    {
                        Console.WriteLine($"  Objeto filho ficou vazio e foi removido: {propertyName}");
                    }
                    // NÃO adicionar o objeto vazio
                }
                continue;
            }

            // REGRA 4: Remover tudo o resto (strings, números, booleanos não essenciais)
            if (verbose)
            {
                Console.WriteLine($"  Campo removido: {propertyName}");
            }
        }

        return cleanedObject;
    }

    /// <summary>
    /// Verifica se um token contém campos essenciais
    /// </summary>
    private bool HasEssentialFields(JToken token)
    {
        if (token == null) return false;
        
        switch (token.Type)
        {
            case JTokenType.Object:
                var obj = (JObject)token;
                // Se o objeto não tem propriedades, não tem campos essenciais
                if (!obj.HasValues) return false;
                
                foreach (var property in obj.Properties())
                {
                    // Se tem campo essencial próprio, retorna true
                    if (_essentialFields.Contains(property.Name))
                        return true;
                    
                    // Se o valor da propriedade tem campos essenciais, retorna true
                    if (HasEssentialFields(property.Value))
                        return true;
                }
                return false;
                
            case JTokenType.Array:
                var arr = (JArray)token;
                // Se o array não tem itens, não tem campos essenciais
                if (arr.Count == 0) return false;
                
                foreach (var item in arr)
                {
                    if (HasEssentialFields(item))
                        return true;
                }
                return false;
                
            default:
                // Para outros tipos (string, número, booleano), não há campos essenciais
                return false;
        }
    }

    /// <summary>
    /// NOVA LÓGICA: Processar cada item do array recursivamente, esvaziando objetos
    /// </summary>
    private JArray CleanJArray(JArray jArray, bool verbose)
    {
        var cleanedArray = new JArray();

        foreach (var item in jArray)
        {
            var cleanedItem = CleanTokenRecursively(item, verbose);
            
            // IMPORTANTE: Só adicionar se o item limpo contém campos essenciais
            if (HasEssentialFields(cleanedItem))
            {
                cleanedArray.Add(cleanedItem);
                if (verbose)
                {
                    Console.WriteLine($"  Item com campos essenciais mantido no array");
                }
            }
            else 
            {
                if (verbose)
                {
                    Console.WriteLine($"  Item sem campos essenciais removido do array");
                }
            }
        }

        if (verbose && jArray.Count != cleanedArray.Count)
        {
            Console.WriteLine($"  Array processado: {jArray.Count} -> {cleanedArray.Count} itens");
        }

        return cleanedArray;
    }

    /// <summary>
    /// Verifica se um token está vazio (sem campos essenciais)
    /// </summary>
    private bool IsEmptyToken(JToken token)
    {
        if (token == null)
            return true;

        switch (token.Type)
        {
            case JTokenType.Object:
                var obj = (JObject)token;
                // Objeto vazio se não tem propriedades
                if (!obj.HasValues) return true;
                
                // Verificar se tem campos essenciais próprios
                foreach (var property in obj.Properties())
                {
                    if (_essentialFields.Contains(property.Name))
                        return false; // Se tem campo essencial, não é vazio
                }
                
                // Se não tem campos essenciais próprios, verificar se filhos têm
                foreach (var property in obj.Properties())
                {
                    if (!IsEmptyToken(property.Value))
                        return false; // Se pelo menos um filho não é vazio, o objeto não é vazio
                }
                return true; // Todos os filhos são vazios

            case JTokenType.Array:
                var arr = (JArray)token;
                // Array vazio se não tem itens OU se todos os itens são vazios
                if (arr.Count == 0) return true;
                
                // Verificar se todos os itens são vazios
                foreach (var item in arr)
                {
                    if (!IsEmptyToken(item))
                        return false; // Se pelo menos um item não é vazio, o array não é vazio
                }
                return true; // Todos os itens são vazios

            default:
                // Para outros tipos (string, número, booleano), sempre é vazio (não são campos essenciais)
                return true;
        }
    }

    /// <summary>
    /// SEGUNDA PASSAGEM: Remove arrays vazios [] e objetos vazios {}
    /// </summary>
    private JToken RemoveEmptyStructures(JToken token, bool verbose)
    {
        if (token == null)
            return token;

        switch (token.Type)
        {
            case JTokenType.Object:
                return RemoveEmptyStructuresFromObject((JObject)token, verbose);
            
            case JTokenType.Array:
                return token; // Arrays não são processados aqui, apenas removidos se vazios
            
            default:
                return token;
        }
    }

    /// <summary>
    /// Remove propriedades que contêm arrays vazios ou objetos vazios
    /// </summary>
    private JObject RemoveEmptyStructuresFromObject(JObject jObject, bool verbose)
    {
        var cleanedObject = new JObject();
        
        foreach (var property in jObject.Properties())
        {
            var propertyName = property.Name;
            var propertyValue = property.Value;

            // Se é um array vazio, não adicionar
            if (propertyValue is JArray arr && arr.Count == 0)
            {
                if (verbose)
                {
                    Console.WriteLine($"  Array vazio removido: {propertyName}");
                }
                continue;
            }

            // Se é um objeto vazio (sem campos essenciais), não adicionar
            if (propertyValue is JObject obj && IsObjectEmpty(obj))
            {
                if (verbose)
                {
                    Console.WriteLine($"  Objeto vazio removido: {propertyName}");
                }
                continue;
            }

            // Se é um objeto não vazio, processar recursivamente
            if (propertyValue is JObject)
            {
                var cleanedChild = RemoveEmptyStructuresFromObject((JObject)propertyValue, verbose);
                // Verificar se o objeto filho ficou vazio após a limpeza
                if (IsObjectEmpty(cleanedChild))
                {
                    if (verbose)
                    {
                        Console.WriteLine($"  Objeto filho ficou vazio após limpeza: {propertyName}");
                    }
                    continue;
                }
                cleanedObject[propertyName] = cleanedChild;
                continue;
            }

            // Se é um array não vazio, processar itens recursivamente
            if (propertyValue is JArray)
            {
                var cleanedArray = CleanArrayItems((JArray)propertyValue, verbose);
                if (cleanedArray.Count > 0) // Só adicionar se não ficou vazio
                {
                    cleanedObject[propertyName] = cleanedArray;
                }
                else if (verbose)
                {
                    Console.WriteLine($"  Array ficou vazio após limpeza: {propertyName}");
                }
                continue;
            }

            // Para outros tipos, manter como está
            cleanedObject[propertyName] = propertyValue;
        }

        return cleanedObject;
    }

    /// <summary>
    /// Verifica se um objeto está vazio (sem campos essenciais)
    /// </summary>
    private bool IsObjectEmpty(JObject obj)
    {
        if (!obj.HasValues) return true;
        
        foreach (var property in obj.Properties())
        {
            // Se tem campo essencial, não é vazio
            if (_essentialFields.Contains(property.Name))
                return false;
            
            // Se é um array não vazio, não é vazio
            if (property.Value is JArray arr && arr.Count > 0)
                return false;
            
            // Se é um objeto não vazio, não é vazio
            if (property.Value is JObject childObj && !IsObjectEmpty(childObj))
                return false;
        }
        
        return true; // Todas as propriedades são vazias
    }

    /// <summary>
    /// Processa itens de array recursivamente
    /// </summary>
    private JArray CleanArrayItems(JArray jArray, bool verbose)
    {
        var cleanedArray = new JArray();

        foreach (var item in jArray)
        {
            var cleanedItem = RemoveEmptyStructures(item, verbose);
            cleanedArray.Add(cleanedItem);
        }

        return cleanedArray;
    }

    /// <summary>
    /// Analisa um arquivo JSON existente e conta os campos essenciais sem processá-lo
    /// </summary>
    public (int totalCode, int totalText, int totalValue, int totalEssential) AnalyzeExistingJsonFile(string filePath, bool verbose = false)
    {
        if (verbose)
        {
            Console.WriteLine($"Analisando arquivo: {filePath}");
        }

        try
        {
            var jsonContent = File.ReadAllText(filePath);
            var jsonToken = JToken.Parse(jsonContent);
            
            var stats = AnalyzeJsonToken(jsonToken, verbose);
            
            if (verbose)
            {
                Console.WriteLine();
                Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                           ANÁLISE DE ARQUIVO EXISTENTE                     ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
                Console.WriteLine($"📁 Arquivo: {Path.GetFileName(filePath)}");
                Console.WriteLine($"📊 Campos 'code' encontrados: {stats.totalCode}");
                Console.WriteLine($"📊 Campos 'text' encontrados: {stats.totalText}");
                Console.WriteLine($"📊 Campos 'value' encontrados: {stats.totalValue}");
                Console.WriteLine($"📈 Total de campos essenciais: {stats.totalEssential}");
                Console.WriteLine($"🔑 Chaves essenciais configuradas: {string.Join(", ", ESSENTIAL_FIELD_NAMES)}");
                Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            }
            
            return stats;
        }
        catch (Exception ex)
        {
            if (verbose)
            {
                Console.WriteLine($"❌ Erro ao analisar arquivo: {ex.Message}");
            }
            return (0, 0, 0, 0);
        }
    }

    /// <summary>
    /// Analisa um token JSON e conta os campos essenciais
    /// </summary>
    private (int totalCode, int totalText, int totalValue, int totalEssential) AnalyzeJsonToken(JToken token, bool verbose)
    {
        var totalCode = 0;
        var totalText = 0;
        var totalValue = 0;

        if (token == null)
            return (totalCode, totalText, totalValue, totalCode + totalText + totalValue);

        switch (token.Type)
        {
            case JTokenType.Object:
                var obj = (JObject)token;
                foreach (var property in obj.Properties())
                {
                    if (_essentialFields.Contains(property.Name))
                    {
                        // Usar a mesma lógica de comparação que a limpeza
                        switch (property.Name)
                        {
                            case "code":
                                totalCode++;
                                break;
                            case "text":
                                totalText++;
                                break;
                            case "value":
                                totalValue++;
                                break;
                        }
                    }
                    
                    // Analisar recursivamente o valor da propriedade
                    var childStats = AnalyzeJsonToken(property.Value, verbose);
                    totalCode += childStats.totalCode;
                    totalText += childStats.totalText;
                    totalValue += childStats.totalValue;
                }
                break;

            case JTokenType.Array:
                var array = (JArray)token;
                foreach (var item in array)
                {
                    var itemStats = AnalyzeJsonToken(item, verbose);
                    totalCode += itemStats.totalCode;
                    totalText += itemStats.totalText;
                    totalValue += itemStats.totalValue;
                }
                break;

            default:
                // Para outros tipos (string, número, booleano), não há campos essenciais
                break;
        }

        return (totalCode, totalText, totalValue, totalCode + totalText + totalValue);
    }
}

