# Sistema de Gestión de Gimnasio

Proyecto de Taller de Base de Datos: base de datos **GimnasioDB** (SQL Server) y aplicación de escritorio en **C# WinForms (.NET 9)**.

**Equipo (un catálogo por integrante):** Aguirre Franco Jesús Antonio (SOCIO) · Díaz Romero Diego Alonso (MEMBRESIAS) · Aguilar Corrales Jesús Antonio (ENTRENADORES, movimientos PAGOS y ASIGNACION_ENTRENADOR, e integración)

## Cómo ejecutarlo

1. Abrir `sql/GimnasioDB_ejecutable.sql` en SQL Server Management Studio y ejecutarlo completo (F5). Crea la base de datos con sus tablas, reglas, funciones, vistas, procedimientos, triggers y datos de prueba. Si la base ya existe la borra y la vuelve a crear.
2. Abrir `ProyectoGimnasio.sln` en Visual Studio 2022 y presionar F5.
3. Iniciar sesión:

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `admin123` | Administrador (todo el sistema) |
| `recepcion` | `recep123` | Recepción (Inicio, Socios, Pagos y Asignaciones) |

La conexión está en `GimnasioApp/Datos/Db.cs`:
`Server=.\SQLEXPRESS;Database=GimnasioDB;Integrated Security=True;TrustServerCertificate=True`.
Si en otra computadora la instancia de SQL Server tiene otro nombre, solo cambia `.\SQLEXPRESS` en esa línea.

## Estructura del proyecto (quién hizo qué)

| Carpeta | Pantallas | Integrante |
|---|---|---|
| `Modulos/Socios` | Catálogo SOCIO: socios, alta/edición, expediente del socio | Aguirre Franco Jesús Antonio |
| `Modulos/Membresias` | Catálogo MEMBRESIAS con su formulario e historial de precios | Díaz Romero Diego Alonso |
| `Modulos/Entrenadores` | Catálogo ENTRENADORES con su formulario | Aguilar Corrales Jesús Antonio |
| `Modulos/Movimientos` | Pagos, Asignaciones y Reportes | Aguilar Corrales Jesús Antonio |
| `Modulos/UcInicio.cs`, `FrmLogin.cs`, `FrmPrincipal.cs` | Inicio, login y menú principal | Aguilar Corrales Jesús Antonio (integración) |
| `Datos/` y `Comun/` | Conexión a la BD, estilos y formularios base que comparten todas las pantallas | Equipo |

Cada pantalla tiene un comentario al inicio que dice quién la elaboró y qué procedimientos, vistas o triggers usa.

## Qué hace el sistema

- **Inicio:** socios vigentes, por vencer en 7 días, vencidos, ingresos del mes y entrenadores activos; lista de membresías por vencer con botón para cobrar.
- **Socios:** buscar, dar de alta, editar, registrar pago, ver expediente (pagos, entrenadores y bitácora) y dar de baja. Si el socio ya tiene pagos se marca como *Cancelada* en lugar de borrarse.
- **Pagos:** cobrar una membresía (calcula el vencimiento; si el socio sigue vigente, la nueva empieza cuando termina la actual), consultar por periodo y cancelar pagos (solo administrador).
- **Asignaciones:** asignar entrenador a un socio vigente y finalizar asignaciones.
- **Membresías y Entrenadores** (administrador): altas, cambios, bajas e historial de precios.
- **Reportes** (administrador): ingresos por periodo (por membresía y por método de pago), ingresos por mes, bitácora de socios e historial de precios.

Todos los cambios a la base de datos se hacen con procedimientos almacenados; los mensajes de error que se muestran al usuario vienen de los `THROW` de esos procedimientos y de los triggers.

La base de datos tiene 7 triggers: cinco `AFTER` (bitácora de socios, historial de precios, evitar baja de entrenadores, estado del socio al pagar y validación de asignaciones) y dos `INSTEAD OF DELETE` (`tr_Membresia_EvitarBorrado` y `tr_Entrenador_EvitarBorrado`), que en lugar de borrar una membresía o un entrenador con movimientos los pasan a 'Inactivo'.

## Guía de estudio

`Guia_de_estudio_Proyecto_Gimnasio.docx` (y su PDF) explica cómo poner a funcionar el proyecto y, por integrante, sus tablas, reglas, funciones, vistas, procedimientos, transacciones y triggers, con preguntas probables y un guion para la demostración.

`Presentacion_de_estudio_Gimnasio.pptx` (y su PDF) es la versión en diapositivas para repasar: una sección por integrante con su catálogo, objetos, preguntas probables y el guion de la demostración.

## Archivos para entregar

- **ACT-U6-2:** `sql/GimnasioDB.sql` (versión sin `GO`, como la pidió la maestra; para crear la base de datos de una sola vez usa `sql/GimnasioDB_ejecutable.sql`, que es el mismo script con los separadores `GO`)
- **ACT-U6-3:** `Rubrica_por_Equipo_Gimnasio.xlsx`
