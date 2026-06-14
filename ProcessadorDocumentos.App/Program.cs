using System;
using System.IO;
using System.Text.Json;
using ProcessadorDocumentos.App.Models;
using ProcessadorDocumentos.App.Validators;
using ProcessadorDocumentos.App.Services;

// 1. Configurar os caminhos dos arquivos
string inputPath = "input.json";
string outputPath = "output.json";

Console.WriteLine("Iniciando o processamento do lote...");

// 2. Verificar se o arquivo realmente existe
if (!File.Exists(inputPath))
{
    Console.WriteLine($"Erro: Arquivo '{inputPath}' não foi encontrado na pasta!");
    return;
}

// 3. Ler o arquivo de texto e converter (Deserializar) para Objeto C#
string jsonInput = File.ReadAllText(inputPath);
var opcoesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var loteEntrada = JsonSerializer.Deserialize<LoteEntrada>(jsonInput, opcoesJson);

// 4. Iniciar as engrenagens (Validador e Serviço)
var validador = new DocumentoValidator();
var servico = new DocumentoProcessorService(validador);

// 5. Processar os documentos em memória
var resultado = servico.Process(loteEntrada);

// 6. Converter o resultado de volta para JSON (Serializar) e salvar
var opcoesSaida = new JsonSerializerOptions { WriteIndented = true }; // Deixa o JSON formatado e bonito
string jsonOutput = JsonSerializer.Serialize(resultado, opcoesSaida);

File.WriteAllText(outputPath, jsonOutput);

Console.WriteLine($"Processamento concluído com sucesso! Abra o arquivo '{outputPath}' para ver o resultado.");