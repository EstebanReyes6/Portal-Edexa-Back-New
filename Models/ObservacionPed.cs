using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class ObservacionPed
{
    public int Id { get; set; }

    public int? Pedido { get; set; }

    public string? Observacion { get; set; }

    public DateTime? FechaRegistro { get; set; }
}
