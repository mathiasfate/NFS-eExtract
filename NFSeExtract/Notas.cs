using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NFSeExtract;

public class Notas
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int id { get; set; }
    public int Numero { get; set; }
    public string Prestador { get; set; }
    public string Tomador { get; set; }
    public DateOnly DataEmissao { get; set; }
    public string Descricao { get; set; }
    public double Valor { get; set; }
}