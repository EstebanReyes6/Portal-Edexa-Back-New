using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public int Estado { get; set; }

    public string TipoUsuario { get; set; } = null!;

    public int? PedidoDiaInicial { get; set; }

    public int? PedidoDiaFinal { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public virtual ICollection<RelUsuariosCliente> RelUsuariosClientes { get; set; } = new List<RelUsuariosCliente>();
}
