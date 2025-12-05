using System;
using System.Linq;
using System.Collections.Generic;
using APIFarmacia.Models;
using Microsoft.EntityFrameworkCore;

// Alias para BCrypt
using BCryptNet = BCrypt.Net.BCrypt;

namespace APIFarmacia.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Asegurarse que la BD existe (migraciones ya se aplican en Program.cs)
            context.Database.EnsureCreated();

            // ==========================
            // ROLES
            // ==========================
            if (!context.Roles.Any())
            {
                var roles = new List<Rol>
                {
                    new Rol { Nombre = "Administrador" },
                    new Rol { Nombre = "Farmacéutico" },
                    new Rol { Nombre = "Vendedor" },
                    new Rol { Nombre = "Cliente" }
                };

                context.Roles.AddRange(roles);
                context.SaveChanges();
            }

            var rolAdmin = context.Roles.Single(r => r.Nombre == "Administrador");
            var rolFarmaceutico = context.Roles.Single(r => r.Nombre == "Farmacéutico");
            var rolVendedor = context.Roles.Single(r => r.Nombre == "Vendedor");
            var rolCliente = context.Roles.Single(r => r.Nombre == "Cliente");

            // ==========================
            // MÉTODOS DE PAGO
            // ==========================
            if (!context.MetodosPago.Any())
            {
                var metodos = new List<Metodo_Pago>
                {
                    new Metodo_Pago { Nombre = "Efectivo" },
                    new Metodo_Pago { Nombre = "QR" }
                };
                context.MetodosPago.AddRange(metodos);
                context.SaveChanges();
            }

            var metodoEfectivo = context.MetodosPago.Single(m => m.Nombre == "Efectivo");
            var metodoQr = context.MetodosPago.Single(m => m.Nombre == "QR");

            // ==========================
            // TIPOS DE ALERTA
            // Prioridad: 1 = baja, 2 = media, 3 = crítica
            // ==========================
            if (!context.Tipo_Alertas.Any())
            {
                var tiposAlertas = new List<Tipo_Alerta>
                {
                    new Tipo_Alerta
                    {
                        Nombre    = "Stock cercano al mínimo",
                        Prioridad = 1
                    },
                    new Tipo_Alerta
                    {
                        Nombre    = "Stock mínimo alcanzado",
                        Prioridad = 2
                    },
                    new Tipo_Alerta
                    {
                        Nombre    = "Sin stock",
                        Prioridad = 3
                    },
                    new Tipo_Alerta
                    {
                        Nombre    = "Próximo a vencer",
                        Prioridad = 2
                    }
                };

                context.Tipo_Alertas.AddRange(tiposAlertas);
                context.SaveChanges();
            }

            var alertaCercanoMinimo = context.Tipo_Alertas.Single(t => t.Nombre == "Stock cercano al mínimo");
            var alertaMinimo = context.Tipo_Alertas.Single(t => t.Nombre == "Stock mínimo alcanzado");
            var alertaSinStock = context.Tipo_Alertas.Single(t => t.Nombre == "Sin stock");
            var alertaProxVencer = context.Tipo_Alertas.Single(t => t.Nombre == "Próximo a vencer");

            // ==========================
            // CATEGORÍAS
            // ==========================
            if (!context.Categorias.Any())
            {
                var categorias = new List<Categoria>
                {
                    new Categoria { Nombre = "Analgésicos" },
                    new Categoria { Nombre = "Antibióticos" },
                    new Categoria { Nombre = "Antigripales" },
                    new Categoria { Nombre = "Vitaminas" },
                    new Categoria { Nombre = "Cuidado digestivo" }
                };

                context.Categorias.AddRange(categorias);
                context.SaveChanges();
            }

            var catAnalgesicos = context.Categorias.Single(c => c.Nombre == "Analgésicos");
            var catAntibioticos = context.Categorias.Single(c => c.Nombre == "Antibióticos");
            var catAntigripales = context.Categorias.Single(c => c.Nombre == "Antigripales");
            var catVitaminas = context.Categorias.Single(c => c.Nombre == "Vitaminas");

            // ==========================
            // PRESENTACIONES
            // ==========================
            if (!context.Presentaciones.Any())
            {
                var presentaciones = new List<Presentacion>
                {
                    new Presentacion { Nombre = "Tabletas" },
                    new Presentacion { Nombre = "Cápsulas" },
                    new Presentacion { Nombre = "Jarabe" },
                    new Presentacion { Nombre = "Gotas" },
                    new Presentacion { Nombre = "Crema" }
                };

                context.Presentaciones.AddRange(presentaciones);
                context.SaveChanges();
            }

            var presTabletas = context.Presentaciones.Single(p => p.Nombre == "Tabletas");
            var presCapsulas = context.Presentaciones.Single(p => p.Nombre == "Cápsulas");
            var presJarabe = context.Presentaciones.Single(p => p.Nombre == "Jarabe");
            var presGotas = context.Presentaciones.Single(p => p.Nombre == "Gotas");

            // ==========================
            // LABORATORIOS
            // ==========================
            if (!context.Laboratorios.Any())
            {
                var labs = new List<Laboratorio>
                {
                    new Laboratorio { Nombre = "Laboratorios Inti"},
                    new Laboratorio { Nombre = "Laboratorios Bagó"},
                    new Laboratorio { Nombre = "Sigma"},
                    new Laboratorio { Nombre = "La Santé" },
                    new Laboratorio { Nombre = "Genéricos Bolivia"}
                };

                context.Laboratorios.AddRange(labs);
                context.SaveChanges();
            }

            var labInti = context.Laboratorios.Single(l => l.Nombre == "Laboratorios Inti");
            var labBago = context.Laboratorios.Single(l => l.Nombre == "Laboratorios Bagó");
            var labSigma = context.Laboratorios.Single(l => l.Nombre == "Sigma");

            // ==========================
            // PROVEEDORES
            // ==========================
            if (!context.Proveedores.Any())
            {
                var proveedores = new List<Proveedor>
                {
                    new Proveedor
                    {
                        Razon_Social = "Distribuidora Central de Medicamentos",
                        Nit          = "1234567011",
                        Telefono     = "76500001",
                        Correo       = "compras@distcentral.bo"
                    },
                    new Proveedor
                    {
                        Razon_Social = "Mayorista Farma Sur",
                        Nit          = "2345678012",
                        Telefono     = "76500002",
                        Correo       = "ventas@farmasur.bo"
                    }
                };

                context.Proveedores.AddRange(proveedores);
                context.SaveChanges();
            }

            var provCentral = context.Proveedores.First();
            var provSur = context.Proveedores.Skip(1).First();

            // ==========================
            // PERSONAS (USUARIOS / CLIENTES)
            // ==========================
            if (!context.Personas.Any())
            {
                // Contraseñas en texto claro para ti (todas cumplen política):
                // Admin:       Admin123!
                // Farmacéuticos: Farma123!
                // Vendedores:  Vende123!
                // Clientes:    Cliente123!

                var admin = new Persona
                {
                    Nombres = "Ana",
                    Apellidos = "Administrador",
                    Ci = "10000001",
                    Correo = "admin@farmacia.bo",
                    Password = BCryptNet.HashPassword("Admin123!"),
                    Rol_Id = rolAdmin.Id,
                    Activo = true
                };

                var farmaceuticos = new List<Persona>
                {
                    new Persona
                    {
                        Nombres   = "Carlos",
                        Apellidos = "Farmaceutico",
                        Ci        = "20000001",
                        Correo    = "carlos.farma@farmacia.bo",
                        Password  = BCryptNet.HashPassword("Farma123!"),
                        Rol_Id    = rolFarmaceutico.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Lucia",
                        Apellidos = "Flores",
                        Ci        = "20000002",
                        Correo    = "lucia.farma@farmacia.bo",
                        Password  = BCryptNet.HashPassword("Farma123!"),
                        Rol_Id    = rolFarmaceutico.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Miguel",
                        Apellidos = "Salazar",
                        Ci        = "20000003",
                        Correo    = "miguel.farma@farmacia.bo",
                        Password  = BCryptNet.HashPassword("Farma123!"),
                        Rol_Id    = rolFarmaceutico.Id,
                        Activo    = true
                    }
                };

                var vendedores = new List<Persona>
                {
                    new Persona
                    {
                        Nombres   = "Jose",
                        Apellidos = "Vargas",
                        Ci        = "30000001",
                        Correo    = "jose.vende@farmacia.bo",
                        Password  = BCryptNet.HashPassword("Vende123!"),
                        Rol_Id    = rolVendedor.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Paola",
                        Apellidos = "Rojas",
                        Ci        = "30000002",
                        Correo    = "paola.vende@farmacia.bo",
                        Password  = BCryptNet.HashPassword("Vende123!"),
                        Rol_Id    = rolVendedor.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Diego",
                        Apellidos = "Lopez",
                        Ci        = "30000003",
                        Correo    = "diego.vende@farmacia.bo",
                        Password  = BCryptNet.HashPassword("Vende123!"),
                        Rol_Id    = rolVendedor.Id,
                        Activo    = true
                    }
                };

                var clientes = new List<Persona>
                {
                    new Persona
                    {
                        Nombres   = "Juan",
                        Apellidos = "Perez",
                        Ci        = "40000001",
                        Correo    = "juan.perez@cliente.bo",
                        Password  = BCryptNet.HashPassword("Cliente123!"),
                        Rol_Id    = rolCliente.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Maria",
                        Apellidos = "Gonzales",
                        Ci        = "40000002",
                        Correo    = "maria.gonzales@cliente.bo",
                        Password  = BCryptNet.HashPassword("Cliente123!"),
                        Rol_Id    = rolCliente.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Luis",
                        Apellidos = "Torrez",
                        Ci        = "40000003",
                        Correo    = "luis.torrez@cliente.bo",
                        Password  = BCryptNet.HashPassword("Cliente123!"),
                        Rol_Id    = rolCliente.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Carla",
                        Apellidos = "Fernandez",
                        Ci        = "40000004",
                        Correo    = "carla.fernandez@cliente.bo",
                        Password  = BCryptNet.HashPassword("Cliente123!"),
                        Rol_Id    = rolCliente.Id,
                        Activo    = true
                    },
                    new Persona
                    {
                        Nombres   = "Ruben",
                        Apellidos = "Aguilar",
                        Ci        = "40000005",
                        Correo    = "ruben.aguilar@cliente.bo",
                        Password  = BCryptNet.HashPassword("Cliente123!"),
                        Rol_Id    = rolCliente.Id,
                        Activo    = true
                    }
                };

                context.Personas.Add(admin);
                context.Personas.AddRange(farmaceuticos);
                context.Personas.AddRange(vendedores);
                context.Personas.AddRange(clientes);
                context.SaveChanges();
            }

            var adminPersona = context.Personas.Include(p => p.Rol).Single(p => p.Rol_Id == rolAdmin.Id);
            var unFarmaceutico = context.Personas.Include(p => p.Rol).First(p => p.Rol_Id == rolFarmaceutico.Id);
            var unVendedor = context.Personas.Include(p => p.Rol).First(p => p.Rol_Id == rolVendedor.Id);
            var clienteJuan = context.Personas.Single(p => p.Correo == "juan.perez@cliente.bo");

            // ==========================
            // MEDICAMENTOS
            // ==========================
            if (!context.Medicamentos.Any())
            {
                var medicamentos = new List<Medicamento>
                {
                    new Medicamento
                    {
                        Nombre_Comercial   = "Paracetamol 500 mg",
                        Nombre_Generico    = "Paracetamol",
                        Codigo_Barras      = "7750001000001",
                        Descripcion        = "Analgésico y antipirético",
                        Stock_Actual       = 200,
                        Stock_Minimo       = 50,
                        Fecha_Vencimiento  = DateTime.Today.AddYears(1),
                        Precio_Lista       = 5.50m,
                        Requiere_Receta    = false,
                        Laboratorio_Id     = labInti.Id,
                        Categoria_Id       = catAnalgesicos.Id,
                        Presentacion_Id    = presTabletas.Id
                    },
                    new Medicamento
                    {
                        Nombre_Comercial   = "Ibuprofeno 400 mg",
                        Nombre_Generico    = "Ibuprofeno",
                        Codigo_Barras      = "7750001000002",
                        Descripcion        = "Antiinflamatorio no esteroideo",
                        Stock_Actual       = 60,
                        Stock_Minimo       = 40,
                        Fecha_Vencimiento  = DateTime.Today.AddMonths(10),
                        Precio_Lista       = 6.80m,
                        Requiere_Receta    = false,
                        Laboratorio_Id     = labSigma.Id,
                        Categoria_Id       = catAnalgesicos.Id,
                        Presentacion_Id    = presCapsulas.Id
                    },
                    new Medicamento
                    {
                        Nombre_Comercial   = "Amoxicilina 500 mg",
                        Nombre_Generico    = "Amoxicilina",
                        Codigo_Barras      = "7750001000003",
                        Descripcion        = "Antibiótico betalactámico",
                        Stock_Actual       = 30,
                        Stock_Minimo       = 25,
                        Fecha_Vencimiento  = DateTime.Today.AddMonths(6),
                        Precio_Lista       = 18.50m,
                        Requiere_Receta    = true,
                        Laboratorio_Id     = labBago.Id,
                        Categoria_Id       = catAntibioticos.Id,
                        Presentacion_Id    = presCapsulas.Id
                    },
                    new Medicamento
                    {
                        Nombre_Comercial   = "Jarabe Antigripal Noche",
                        Nombre_Generico    = "Combinación antigripal",
                        Codigo_Barras      = "7750001000004",
                        Descripcion        = "Jarabe para síntomas de resfrío",
                        Stock_Actual       = 10,
                        Stock_Minimo       = 15,
                        Fecha_Vencimiento  = DateTime.Today.AddMonths(4),
                        Precio_Lista       = 22.00m,
                        Requiere_Receta    = false,
                        Laboratorio_Id     = labInti.Id,
                        Categoria_Id       = catAntigripales.Id,
                        Presentacion_Id    = presJarabe.Id
                    },
                    new Medicamento
                    {
                        Nombre_Comercial   = "Vitamina C 1 g",
                        Nombre_Generico    = "Ácido ascórbico",
                        Codigo_Barras      = "7750001000005",
                        Descripcion        = "Tabletas efervescentes de vitamina C",
                        Stock_Actual       = 0,
                        Stock_Minimo       = 20,
                        Fecha_Vencimiento  = DateTime.Today.AddMonths(8),
                        Precio_Lista       = 12.00m,
                        Requiere_Receta    = false,
                        Laboratorio_Id     = labSigma.Id,
                        Categoria_Id       = catVitaminas.Id,
                        Presentacion_Id    = presTabletas.Id
                    }
                };

                context.Medicamentos.AddRange(medicamentos);
                context.SaveChanges();
            }

            var medParacetamol = context.Medicamentos.Single(m => m.Nombre_Comercial == "Paracetamol 500 mg");
            var medIbuprofeno = context.Medicamentos.Single(m => m.Nombre_Comercial == "Ibuprofeno 400 mg");
            var medAmoxicilina = context.Medicamentos.Single(m => m.Nombre_Comercial == "Amoxicilina 500 mg");
            var medJarabeNoche = context.Medicamentos.Single(m => m.Nombre_Comercial == "Jarabe Antigripal Noche");
            var medVitaminaC = context.Medicamentos.Single(m => m.Nombre_Comercial == "Vitamina C 1 g");

            // ==========================
            // COMPRAS + DETALLES
            // ==========================
            if (!context.Compras.Any())
            {
                var compra1 = new Compra
                {
                    Fecha_Compra = DateTime.Today.AddDays(-15),
                    Numero_Factura = "C-001-0001",
                    Proveedor_Id = provCentral.Id,
                    Usuario_Id = unFarmaceutico.Id,
                    Total_Compra = 0m
                };

                var compra2 = new Compra
                {
                    Fecha_Compra = DateTime.Today.AddDays(-7),
                    Numero_Factura = "C-001-0002",
                    Proveedor_Id = provSur.Id,
                    Usuario_Id = unFarmaceutico.Id,
                    Total_Compra = 0m
                };

                context.Compras.AddRange(compra1, compra2);
                context.SaveChanges();

                var detallesCompra = new List<Detalle_Compra>
                {
                    new Detalle_Compra
                    {
                        Compra_Id      = compra1.Id,
                        Medicamento_Id = medParacetamol.Id,
                        Cantidad       = 150,
                        Costo_Unitario = 3.00m
                    },
                    new Detalle_Compra
                    {
                        Compra_Id      = compra1.Id,
                        Medicamento_Id = medIbuprofeno.Id,
                        Cantidad       = 80,
                        Costo_Unitario = 4.50m
                    },
                    new Detalle_Compra
                    {
                        Compra_Id      = compra2.Id,
                        Medicamento_Id = medAmoxicilina.Id,
                        Cantidad       = 40,
                        Costo_Unitario = 12.00m
                    },
                    new Detalle_Compra
                    {
                        Compra_Id      = compra2.Id,
                        Medicamento_Id = medVitaminaC.Id,
                        Cantidad       = 30,
                        Costo_Unitario = 7.50m
                    }
                };

                context.DetallesCompra.AddRange(detallesCompra);
                context.SaveChanges();

                compra1.Total_Compra = detallesCompra
                    .Where(d => d.Compra_Id == compra1.Id)
                    .Sum(d => d.Cantidad * d.Costo_Unitario);

                compra2.Total_Compra = detallesCompra
                    .Where(d => d.Compra_Id == compra2.Id)
                    .Sum(d => d.Cantidad * d.Costo_Unitario);

                context.SaveChanges();
            }

            // ==========================
            // VENTAS + DETALLES
            // ==========================
            if (!context.Ventas.Any())
            {
                var venta1 = new Venta
                {
                    Fecha_Venta = DateTime.Today.AddDays(-3),
                    Usuario_Id = unVendedor.Id,
                    Cliente_Id = clienteJuan.Id,
                    Metodo_Pago_Id = metodoEfectivo.Id,
                    Total_Venta = 0m
                };

                var venta2 = new Venta
                {
                    Fecha_Venta = DateTime.Today.AddDays(-1),
                    Usuario_Id = unVendedor.Id,
                    Cliente_Id = null, // venta mostrador
                    Metodo_Pago_Id = metodoQr.Id,
                    Total_Venta = 0m
                };

                context.Ventas.AddRange(venta1, venta2);
                context.SaveChanges();

                var detallesVenta = new List<Detalle_Venta>
                {
                    new Detalle_Venta
                    {
                        Venta_Id        = venta1.Id,
                        Medicamento_Id  = medParacetamol.Id,
                        Cantidad        = 5,
                        Precio_Unitario = medParacetamol.Precio_Lista,
                        Subtotal        = 5 * medParacetamol.Precio_Lista
                    },
                    new Detalle_Venta
                    {
                        Venta_Id        = venta1.Id,
                        Medicamento_Id  = medIbuprofeno.Id,
                        Cantidad        = 3,
                        Precio_Unitario = medIbuprofeno.Precio_Lista,
                        Subtotal        = 3 * medIbuprofeno.Precio_Lista
                    },
                    new Detalle_Venta
                    {
                        Venta_Id        = venta2.Id,
                        Medicamento_Id  = medJarabeNoche.Id,
                        Cantidad        = 2,
                        Precio_Unitario = medJarabeNoche.Precio_Lista,
                        Subtotal        = 2 * medJarabeNoche.Precio_Lista
                    },
                    new Detalle_Venta
                    {
                        Venta_Id        = venta2.Id,
                        Medicamento_Id  = medVitaminaC.Id,
                        Cantidad        = 1,
                        Precio_Unitario = medVitaminaC.Precio_Lista,
                        Subtotal        = 1 * medVitaminaC.Precio_Lista
                    }
                };

                context.DetallesVenta.AddRange(detallesVenta);
                context.SaveChanges();

                venta1.Total_Venta = detallesVenta
                    .Where(d => d.Venta_Id == venta1.Id)
                    .Sum(d => d.Subtotal);

                venta2.Total_Venta = detallesVenta
                    .Where(d => d.Venta_Id == venta2.Id)
                    .Sum(d => d.Subtotal);

                context.SaveChanges();
            }

            // ==========================
            // ALERTAS (SEMILLA)
            // ==========================
            if (!context.Alertas.Any())
            {
                // Ejemplos según stock actual vs mínimo:
                // medJarabeNoche: Stock_Actual = 10, Stock_Minimo = 15 -> stock por debajo del mínimo
                // medVitaminaC:   Stock_Actual = 0,  Stock_Minimo = 20 -> sin stock

                var alertas = new List<Alerta>
                {
                    new Alerta
                    {
                        Medicamento_Id   = medJarabeNoche.Id,
                        Tipo_Alerta_Id   = alertaMinimo.Id, // stock mínimo alcanzado
                        Fecha_Generacion = DateTime.Now.AddHours(-5),
                        Resuelto         = false
                    },
                    new Alerta
                    {
                        Medicamento_Id   = medVitaminaC.Id,
                        Tipo_Alerta_Id   = alertaSinStock.Id,
                        Fecha_Generacion = DateTime.Now.AddHours(-2),
                        Resuelto         = false
                    },
                    new Alerta
                    {
                        Medicamento_Id   = medAmoxicilina.Id,
                        Tipo_Alerta_Id   = alertaCercanoMinimo.Id,
                        Fecha_Generacion = DateTime.Now.AddDays(-1),
                        Resuelto         = false
                    }
                };

                context.Alertas.AddRange(alertas);
                context.SaveChanges();
            }
        }
    }
}
