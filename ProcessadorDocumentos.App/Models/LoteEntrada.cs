using System.Collections.Generic;

namespace ProcessadorDocumentos.App.Models
{
    public class LoteEntrada
    {
        public string LoteId { get; set; } = string.Empty;
        public List<DocumentoEntrada> Documentos { get; set; } = new();
    }

    public class DocumentoEntrada
    {
        public string Id { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Serie { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string CnpjEmitente { get; set; } = string.Empty;
        public string? CnpjDestinatario { get; set; }
        public string DataEmissao { get; set; } = string.Empty;
    }
}
