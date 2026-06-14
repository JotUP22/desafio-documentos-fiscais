using System.Collections.Generic;

namespace ProcessadorDocumentos.App.Models
{
    public class LoteSaida
    {
        public string LoteId { get; set; } = string.Empty;
        public int TotalDocumentos { get; set; }
        public int Validos { get; set; }
        public int Invalidos { get; set; }
        public List<DocumentoProcessado> Processados { get; set; } = new();
    }

    public class DocumentoProcessado
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = "INVALIDO";
        public List<string> Erros { get; set; } = new();
    }
}
