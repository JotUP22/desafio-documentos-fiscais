# Processador de Documentos Fiscais

Aplicação em **.NET 8** construída para ler, processar e validar lotes de documentos fiscais a partir de arquivos JSON. Todo o processamento rola em memória, sem banco de dados, focando em performance.

[cite_start]Para essa primeira etapa [cite: 33, 34][cite_start], estruturei as regras com foco em **NF-e**[cite: 35, 38], mas a arquitetura já está preparada para escalar e receber validações de NFS-e tranquilamente.

# Como rodar o projeto

A aplicação lê um `input.json` local e cospe o resultado consolidado num `output.json`.

1. Pelo terminal, entre na pasta principal:
   ```bash
   cd ProcessadorDocumentos.App