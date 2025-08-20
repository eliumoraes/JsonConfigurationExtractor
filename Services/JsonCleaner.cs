using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using JsonConfigurationExtractor.Models;

namespace JsonConfigurationExtractor.Services;

public class JsonCleaner
{
    private readonly HashSet<string> _essentialFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "code", "text", "value"
    };

    private readonly HashSet<string> _fieldsToRemove = new(StringComparer.OrdinalIgnoreCase)
    {
        "integrations", "expressions", "conditions", "properties", "pipelines", 
        "source", "type", "flags", "variantMode", "endorsementOverride",
        "doNotIntegrateInEndorsement", "integrationValue", "factor", "minSize",
        "maxSize", "minValue", "maxValue", "available", "required", "readOnly",
        "showInCalcForm", "declines", "description", "textExpression",
        "customEvaluationClass", "parameters", "questionValueCodes", "limitedTo",
        "operator", "quotationVariable", "questionCode", "questionProperty",
        "operationProperty", "signal", "years", "stringValue", "intValue",
        "decimalValue", "boolValue", "nullValue", "dateTimeExp", "constantExp",
        "variableExp", "customExp"
    };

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

        var cleanedToken = CleanTokenRecursively(jsonToken, verbose);
        
        if (verbose)
        {
            Console.WriteLine("Limpeza concluída");
        }

        return cleanedToken;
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

    private JObject CleanJObject(JObject jObject, bool verbose)
    {
        var cleanedObject = new JObject();
        var hasEssentialFields = false;

        // Primeiro, verificar se este objeto tem campos essenciais
        foreach (var property in jObject.Properties())
        {
            if (_essentialFields.Contains(property.Name))
            {
                hasEssentialFields = true;
                break;
            }
        }

        // Se não tem campos essenciais, verificar se algum filho tem
        if (!hasEssentialFields)
        {
            foreach (var property in jObject.Properties())
            {
                if (property.Value is JObject childObj)
                {
                    var cleanedChild = CleanJObject(childObj, verbose);
                    if (cleanedChild.HasValues)
                    {
                        hasEssentialFields = true;
                        break;
                    }
                }
                else if (property.Value is JArray childArray)
                {
                    var cleanedArray = CleanJArray(childArray, verbose);
                    if (cleanedArray.Count > 0)
                    {
                        hasEssentialFields = true;
                        break;
                    }
                }
            }
        }

        // Se não tem campos essenciais nem filhos com campos essenciais, retornar objeto vazio
        if (!hasEssentialFields)
        {
            if (verbose)
            {
                Console.WriteLine($"  Objeto sem campos essenciais removido");
            }
            return new JObject();
        }

        // Processar propriedades
        foreach (var property in jObject.Properties())
        {
            var propertyName = property.Name;
            var propertyValue = property.Value;

            // Pular campos que devem ser removidos
            if (_fieldsToRemove.Contains(propertyName))
            {
                if (verbose)
                {
                    Console.WriteLine($"  Campo removido: {propertyName}");
                }
                continue;
            }

            // Manter campos essenciais
            if (_essentialFields.Contains(propertyName))
            {
                cleanedObject[propertyName] = propertyValue;
                if (verbose)
                {
                    Console.WriteLine($"  Campo essencial mantido: {propertyName}");
                }
                continue;
            }

            // Processar objetos filhos
            if (propertyValue is JObject childObj)
            {
                var cleanedChild = CleanJObject(childObj, verbose);
                if (cleanedChild.HasValues)
                {
                    cleanedObject[propertyName] = cleanedChild;
                    if (verbose)
                    {
                        Console.WriteLine($"  Objeto filho processado: {propertyName}");
                    }
                }
            }
            // Processar arrays filhos
            else if (propertyValue is JArray childArray)
            {
                var cleanedArray = CleanJArray(childArray, verbose);
                if (cleanedArray.Count > 0)
                {
                    cleanedObject[propertyName] = cleanedArray;
                    if (verbose)
                    {
                        Console.WriteLine($"  Array filho processado: {propertyName} ({cleanedArray.Count} itens)");
                    }
                }
            }
            // Manter outros tipos de valores (strings, números, booleanos)
            else
            {
                cleanedObject[propertyName] = propertyValue;
                if (verbose)
                {
                    Console.WriteLine($"  Valor mantido: {propertyName} = {propertyValue}");
                }
            }
        }

        return cleanedObject;
    }

    private JArray CleanJArray(JArray jArray, bool verbose)
    {
        var cleanedArray = new JArray();

        foreach (var item in jArray)
        {
            var cleanedItem = CleanTokenRecursively(item, verbose);
            
            // Adicionar apenas itens não vazios
            if (cleanedItem != null && 
                (cleanedItem.Type != JTokenType.Object || ((JObject)cleanedItem).HasValues) &&
                (cleanedItem.Type != JTokenType.Array || ((JArray)cleanedItem).Count > 0))
            {
                cleanedArray.Add(cleanedItem);
            }
        }

        if (verbose && jArray.Count != cleanedArray.Count)
        {
            Console.WriteLine($"  Array limpo: {jArray.Count} -> {cleanedArray.Count} itens");
        }

        return cleanedArray;
    }
}
