using ProcessadorDocumentos.App.Models;

namespace ProcessadorDocumentos.App.Services
{
    public interface IDocumentoProcessorService
    {
        LoteSaida Process(LoteEntrada lote);
    }
}
