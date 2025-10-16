using System.ComponentModel.DataAnnotations;

namespace MedScheduler.Application.Dtos.Requests;

public record UserLoginRequest(
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email deve ter um formato válido")]
    string Email,
    
    [Required(ErrorMessage = "Senha é obrigatória")]
    [MinLength(6, ErrorMessage = "Senha deve ter pelo menos 6 caracteres")]
    string Password
);