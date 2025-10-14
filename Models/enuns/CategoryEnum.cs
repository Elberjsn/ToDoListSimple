using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Models.enuns;

public enum CategoryEnum
{
        [Display(Name = "Trabalho")]
        Trabalho = 1,
    
        [Display(Name = "Estudo")]
        Estudo = 2,
    
        [Display(Name = "Casa")]
        Casa = 3,
    
        [Display(Name = "Saúde")]
        Saude = 4,
    
        [Display(Name = "Lazer")]
        Lazer = 5,
    
        [Display(Name = "Compras")]
        Compras = 6,
    
        [Display(Name = "Financeiro")]
        Financeiro = 7,
    
        [Display(Name = "Família")]
        Familia = 8,
    
        [Display(Name = "Pessoal")]
        Pessoal = 9,
    
        [Display(Name = "Urgente")]
        Urgente = 10
    

}