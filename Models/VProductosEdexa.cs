using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class VProductosEdexa
{
    public int IdItem { get; set; }

    public string DescripcionItem { get; set; } = null!;

    public string EstadoVenta { get; set; } = null!;

    public string Um { get; set; } = null!;

    public int? CantidadDisponible { get; set; }

    public string? Linea { get; set; }

    public string? Categoria { get; set; }

    public string? Subcategoria { get; set; }

    public string? TipoDeItem { get; set; }

    public decimal Precio { get; set; }

    public decimal? Impuesto { get; set; }

    public decimal? Total { get; set; }

    public DateTime FechaActivacion { get; set; }

    public DateTime? FechaInactivacion { get; set; }

    public string Lista { get; set; } = null!;
}
