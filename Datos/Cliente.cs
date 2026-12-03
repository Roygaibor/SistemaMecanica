using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaMecanica.Datos;

public partial class Cliente
{
    [Key]
    public int IdCliente { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string Telefono { get; set; } = null!;

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
