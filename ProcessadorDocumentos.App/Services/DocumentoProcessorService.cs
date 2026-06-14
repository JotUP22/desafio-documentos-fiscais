using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using ProcessadorDocumentos.App.Models;

namespace ProcessadorDocumentos.App.Services
{
    public class DocumentoProcessorService : IDocumentoProcessorService
    {
        private readonly IValidator<DocumentoEntrada> _validator;

        public DocumentoProcessorService(IValidator<DocumentoEntrada> validator)
        {
            _validator = validator;
        }

        public LoteSaida Process(LoteEntrada lote)
        {
            var resultado = new LoteSaida { LoteId = lote.LoteId };
            var seen = new HashSet<string>();

            foreach (var doc in lote.Documentos)
            {
                resultado.TotalDocumentos++;
                var key = MakeKey(doc);
                var processado = new DocumentoProcessado { Id = doc.Id };

                if (!seen.Add(key))
                {
                    processado.Status = "INVALIDO";
                    processado.Erros.Add("Duplicidade detectada para Tipo+CnpjEmitente+Serie+Numero.");
                    resultado.Invalidos++;
                    resultado.Processados.Add(processado);
                    continue;
                }

                var validation = _validator.Validate(doc);
                if (validation.IsValid)
                {
                    processado.Status = "VALIDO";
                    resultado.Validos++;
                }
                else
                {
                    processado.Status = "INVALIDO";
                    processado.Erros.AddRange(validation.Errors.Select(e => e.ErrorMessage));
                    resultado.Invalidos++;
                }

                resultado.Processados.Add(processado);
            }

            return resultado;
        }

        private static string MakeKey(DocumentoEntrada d)
            => $"{d.Tipo}|{d.CnpjEmitente}|{d.Serie}|{d.Numero}";
    }
}
