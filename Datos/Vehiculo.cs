using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaMecanica.Datos;

public partial class Vehiculo
{
    [Key]
    public int IdVehiculo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Marca { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Modelo { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string Placa { get; set; } = null!;

    public int IdCliente { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("Vehiculos")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
