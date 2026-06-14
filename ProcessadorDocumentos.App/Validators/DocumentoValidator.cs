using System;
using FluentValidation;
using ProcessadorDocumentos.App.Models;

namespace ProcessadorDocumentos.App.Validators
{
    public class DocumentoValidator : AbstractValidator<DocumentoEntrada>
    {
        public DocumentoValidator()
        {
            RuleFor(x => x.Tipo)
                .NotEmpty().WithMessage("Tipo é obrigatório.")
                .Must(t => t == "NFE" || t == "NFSE")
                .WithMessage("Tipo deve ser 'NFE' ou 'NFSE'.");

            RuleFor(x => x.Numero)
                .NotEmpty().WithMessage("Numero não pode ser vazio.");

            RuleFor(x => x.Serie)
                .NotEmpty().WithMessage("Serie não pode ser vazio.");

            RuleFor(x => x.Valor)
                .GreaterThan(0).WithMessage("Valor deve ser maior que zero.");

            RuleFor(x => x.CnpjEmitente)
                .NotEmpty().WithMessage("CnpjEmitente é obrigatório.")
                .Matches(@"^\d{14}$").WithMessage("CnpjEmitente deve conter exatamente 14 dígitos numéricos.");

            When(x => !string.IsNullOrWhiteSpace(x.CnpjDestinatario), () =>
            {
                RuleFor(x => x.CnpjDestinatario)
                    .Matches(@"^\d{14}$").WithMessage("CnpjDestinatario deve conter exatamente 14 dígitos numéricos.");
            });

            RuleFor(x => x.DataEmissao)
                .NotEmpty().WithMessage("DataEmissao é obrigatória.")
                .Must(BeAValidDate).WithMessage("DataEmissao deve ser uma data válida.");
        }

        private bool BeAValidDate(string data)
        {
            return DateTime.TryParse(data, out _);
        }
    }
}
