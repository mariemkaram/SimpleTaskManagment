using FluentValidation;
using SimpleTaskManagment.BLL.DTOs.Task;

namespace SimpleTaskManagment.BLL.Validators.Task
{
    public class UpdateTaskStatusRequestValidator : AbstractValidator<UpdateTaskStatusRequest>
    {
        public UpdateTaskStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid status value");
        }
    }
}
