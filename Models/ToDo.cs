using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Models;

public class ToDo
{
    public int Id { get; set; }
    
    [DisplayName("Titulo")]
    [Required(ErrorMessage = "Titulo é obligatorio")]
    public string Title { get; set; }
    
    [DisplayName("Concluido")]
    public bool IsCompleted { get; set; }
    
    [DisplayName("Criado em")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [DisplayName("Atualizado em")]
    public DateTime? LastUpdate { get; set; }
    
    [DisplayName("Completo em")]
    public DateTime? CompletedAt { get; set; }

    [DisplayName("Descrição")]
    public string? Description { get; set; }
    
    [DisplayName("Prioridade")]
    [Range(1, 5, ErrorMessage = "Prioridade deve ser entre 1 (Alta) e 5 (Baixa)")]
    public int Priority { get; set; } // 1 (High) to 5 (Low)
    
    [DisplayName("Categoria")]
    public string? Category { get; set; }
}