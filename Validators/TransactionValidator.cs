using FluentValidation;
using MyBudgetApi.DTOs;

public class TransactionValidator : AbstractValidator<TransactionCreateDto>
{
    public TransactionValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .MaximumLength(100).WithMessage("Máximo de 100 caracteres.");

        RuleFor(x => x.Value)
            .NotEqual(0).WithMessage("O valor não pode ser zero.");

        RuleFor(x => x.Value).GreaterThan(0);
    }
}