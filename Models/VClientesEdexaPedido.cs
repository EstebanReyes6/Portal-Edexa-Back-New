using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class VClientesEdexaPedido
{
    public string? Nit { get; set; }

    public string? RazonSocial { get; set; }

    public string Idsuc { get; set; } = null!;

    public string? Sucursal { get; set; }
}
