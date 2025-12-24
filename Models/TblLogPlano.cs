using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class TblLogPlano
{
    public int IdLog { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Detalle { get; set; }

    public int? Pedido { get; set; }
}
