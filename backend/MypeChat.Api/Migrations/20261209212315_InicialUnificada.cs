using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MypeChat.Api.Migrations
{
    /// <inheritdoc />
    public partial class InicialUnificada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "negocio",
                columns: table => new
                {
                    IdNegocio = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    Correo = table.Column<string>(type: "text", nullable: true),
                    Direccion = table.Column<string>(type: "text", nullable: true),
                    HorarioDeAtencion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_negocio", x => x.IdNegocio);
                });

            migrationBuilder.CreateTable(
                name: "categoria",
                columns: table => new
                {
                    IdCategoria = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria", x => x.IdCategoria);
                    table.ForeignKey(
                        name: "FK_categoria_negocio_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    NegocioIdNegocio = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cliente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cliente_negocio_NegocioIdNegocio",
                        column: x => x.NegocioIdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio");
                });

            migrationBuilder.CreateTable(
                name: "cupon",
                columns: table => new
                {
                    IdCupon = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "text", nullable: false),
                    TipoDescuento = table.Column<string>(type: "text", nullable: false),
                    ValorDescuento = table.Column<decimal>(type: "numeric", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFinal = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LimiteUsos = table.Column<int>(type: "integer", nullable: true),
                    Estado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cupon", x => x.IdCupon);
                    table.ForeignKey(
                        name: "FK_cupon_negocio_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Rol = table.Column<string>(type: "text", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    NegocioIdNegocio = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_usuario_negocio_NegocioIdNegocio",
                        column: x => x.NegocioIdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio");
                });

            migrationBuilder.CreateTable(
                name: "producto",
                columns: table => new
                {
                    IdProducto = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdCategoria = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Precio = table.Column<decimal>(type: "numeric", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    Imagen = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto", x => x.IdProducto);
                    table.ForeignKey(
                        name: "FK_producto_categoria_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "categoria",
                        principalColumn: "IdCategoria",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_producto_negocio_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "carrito",
                columns: table => new
                {
                    IdCarrito = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    FechaDeCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaDeActualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_carrito", x => x.IdCarrito);
                    table.ForeignKey(
                        name: "FK_carrito_cliente_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "conversacion",
                columns: table => new
                {
                    IdConversacion = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Estado = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversacion", x => x.IdConversacion);
                    table.ForeignKey(
                        name: "FK_conversacion_cliente_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_conversacion_negocio_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "solicitar_asesor",
                columns: table => new
                {
                    IdSolicitarAsesor = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    Motivo = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_solicitar_asesor", x => x.IdSolicitarAsesor);
                    table.ForeignKey(
                        name: "FK_solicitar_asesor_cliente_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_solicitar_asesor_negocio_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pedido",
                columns: table => new
                {
                    IdPedido = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdNegocio = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    IdCupon = table.Column<int>(type: "integer", nullable: true),
                    FechaPedido = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    EstadoPedido = table.Column<string>(type: "text", nullable: false),
                    DireccionEntrega = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedido", x => x.IdPedido);
                    table.ForeignKey(
                        name: "FK_pedido_cliente_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pedido_cupon_IdCupon",
                        column: x => x.IdCupon,
                        principalTable: "cupon",
                        principalColumn: "IdCupon");
                    table.ForeignKey(
                        name: "FK_pedido_negocio_IdNegocio",
                        column: x => x.IdNegocio,
                        principalTable: "negocio",
                        principalColumn: "IdNegocio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_carrito",
                columns: table => new
                {
                    IdDetalleCarrito = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCarrito = table.Column<int>(type: "integer", nullable: false),
                    IdProducto = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_carrito", x => x.IdDetalleCarrito);
                    table.ForeignKey(
                        name: "FK_detalle_carrito_carrito_IdCarrito",
                        column: x => x.IdCarrito,
                        principalTable: "carrito",
                        principalColumn: "IdCarrito",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detalle_carrito_producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "mensaje",
                columns: table => new
                {
                    IdMensaje = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdConversacion = table.Column<int>(type: "integer", nullable: false),
                    Contenido = table.Column<string>(type: "text", nullable: false),
                    TipoMensaje = table.Column<string>(type: "text", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Plataforma = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mensaje", x => x.IdMensaje);
                    table.ForeignKey(
                        name: "FK_mensaje_conversacion_IdConversacion",
                        column: x => x.IdConversacion,
                        principalTable: "conversacion",
                        principalColumn: "IdConversacion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_pedido",
                columns: table => new
                {
                    IdDetallePedido = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdPedido = table.Column<int>(type: "integer", nullable: false),
                    IdProducto = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric", nullable: false),
                    SubTotal = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_pedido", x => x.IdDetallePedido);
                    table.ForeignKey(
                        name: "FK_detalle_pedido_pedido_IdPedido",
                        column: x => x.IdPedido,
                        principalTable: "pedido",
                        principalColumn: "IdPedido",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detalle_pedido_producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pago",
                columns: table => new
                {
                    IdPago = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdPedido = table.Column<int>(type: "integer", nullable: false),
                    MetodoPago = table.Column<string>(type: "text", nullable: false),
                    EstaddPago = table.Column<string>(type: "text", nullable: false),
                    RefTrabsaccion = table.Column<string>(type: "text", nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pago", x => x.IdPago);
                    table.ForeignKey(
                        name: "FK_pago_pedido_IdPedido",
                        column: x => x.IdPedido,
                        principalTable: "pedido",
                        principalColumn: "IdPedido",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_carrito_IdCliente",
                table: "carrito",
                column: "IdCliente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_categoria_IdNegocio",
                table: "categoria",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_cliente_NegocioIdNegocio",
                table: "cliente",
                column: "NegocioIdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_conversacion_IdCliente",
                table: "conversacion",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_conversacion_IdNegocio",
                table: "conversacion",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_cupon_IdNegocio",
                table: "cupon",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_carrito_IdCarrito",
                table: "detalle_carrito",
                column: "IdCarrito");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_carrito_IdProducto",
                table: "detalle_carrito",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_pedido_IdPedido",
                table: "detalle_pedido",
                column: "IdPedido");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_pedido_IdProducto",
                table: "detalle_pedido",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_mensaje_IdConversacion",
                table: "mensaje",
                column: "IdConversacion");

            migrationBuilder.CreateIndex(
                name: "IX_pago_IdPedido",
                table: "pago",
                column: "IdPedido");

            migrationBuilder.CreateIndex(
                name: "IX_pedido_IdCliente",
                table: "pedido",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_pedido_IdCupon",
                table: "pedido",
                column: "IdCupon");

            migrationBuilder.CreateIndex(
                name: "IX_pedido_IdNegocio",
                table: "pedido",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_producto_IdCategoria",
                table: "producto",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_producto_IdNegocio",
                table: "producto",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_solicitar_asesor_IdCliente",
                table: "solicitar_asesor",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_solicitar_asesor_IdNegocio",
                table: "solicitar_asesor",
                column: "IdNegocio");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_NegocioIdNegocio",
                table: "usuario",
                column: "NegocioIdNegocio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detalle_carrito");

            migrationBuilder.DropTable(
                name: "detalle_pedido");

            migrationBuilder.DropTable(
                name: "mensaje");

            migrationBuilder.DropTable(
                name: "pago");

            migrationBuilder.DropTable(
                name: "solicitar_asesor");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "carrito");

            migrationBuilder.DropTable(
                name: "producto");

            migrationBuilder.DropTable(
                name: "conversacion");

            migrationBuilder.DropTable(
                name: "pedido");

            migrationBuilder.DropTable(
                name: "categoria");

            migrationBuilder.DropTable(
                name: "cliente");

            migrationBuilder.DropTable(
                name: "cupon");

            migrationBuilder.DropTable(
                name: "negocio");
        }
    }
}
