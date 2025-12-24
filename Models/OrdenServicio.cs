using System;
using System.Collections.Generic;

namespace Tork.Models;

public partial class OrdenServicio
{
    public int IdOrdenServicio { get; set; }

    public string? NitEmpresa { get; set; }

    public string? IdCeco { get; set; }

    public string? TipoDispensador { get; set; }

    public string? RefDispensador { get; set; }

    public int? Cantidad { get; set; }

    public DateTime? FechaRegistro { get; set; }
}
