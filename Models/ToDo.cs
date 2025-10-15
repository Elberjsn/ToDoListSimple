using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TodoListApp.Models.enuns;

namespace TodoListApp.Models;

public class ToDo
{
    public int Id { get; set; }
    
    [DisplayName("Titulo")]
    [Required(ErrorMessage = "Titulo é obligatorio")]
    [StringLength(50, ErrorMessage = "Titulo não pode ter mais de 50 caracteres")]
    public string Title { get; set; } = null!;
    
    [DisplayName("Concluido")]
    public bool IsCompleted { get; set; }
    
    [DisplayName("Criado em")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [DisplayName("Atualizado em")]
    public DateTime? LastUpdate { get; set; }
    
    [DisplayName("Completo em")]
    public DateTime? CompletedAt { get; set; }

    [DisplayName("Descrição")]
    [MaxLength(1000, ErrorMessage = "Descrição não pode ter mais de 1000 caracteres")]
    public string? Description { get; set; }
    
    [DisplayName("Prioridade")]
    [Range(1, 5, ErrorMessage = "Prioridade deve ser entre 1 (Alta) e 5 (Baixa)")]
    public int Priority { get; set; } // 1 (High) to 5 (Low)
    
    [DisplayName("Categoria")]
    public CategoryEnum? Category { get; set; }

    public string UserName { get; set; }
}