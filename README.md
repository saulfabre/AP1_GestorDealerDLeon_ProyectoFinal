# Gestor Dealer D'Leon & Asociados

## ¿Qué hace el proyecto?

Aplicación web para administrar las operaciones principales de un dealer de vehículos y venta de repuestos. Permite controlar inventarios, registrar clientes y proveedores, gestionar ventas y compras, y dar seguimiento a garantías y seguros. El dashboard resume ventas, inventario y vencimientos próximos.

La interfaz está hecha con Blazor Server y guarda sus datos en SQL Server mediante Entity Framework Core. El repositorio también incluye un proyecto Web API (`DLeon.Api`) con controladores CRUD.

## Aplicación web

- **Aplicación desplegada:** **[Acceder a la aplicación web](https://dealerdleon-cdbpdxafagaraagy.canadacentral-01.azurewebsites.net)**

## Módulos

- **Dashboard:** indicadores de ingresos y ventas, vehículos disponibles, repuestos con poca existencia, compras del mes y garantías o seguros próximos a vencer.
- **Vehículos y modelos:** mantiene modelos y unidades disponibles, sus características, estado, fotos y precios. El catálogo permite consultar vehículos.
- **Ventas de vehículos:** registra clientes, vehículos, cantidades, precios y facturas; actualiza las existencias del inventario.
- **Clientes y proveedores:** mantiene los datos de contacto. Los proveedores se relacionan con los repuestos que se suministran.
- **Repuestos:** controla artículos, precios, fotos y existencias.
- **Compras y ventas de repuestos:** registra los detalles de cada operación y actualiza las existencias automáticamente. Las facturas de repuestos se generan con el formato `FAC-00{ID}`.
- **Garantías y seguros:** registra coberturas y fechas de vigencia relacionadas con ventas de vehículos.
- **Usuarios y permisos:** los administradores crean cuentas, asignan los roles Administrador o Empleado y habilitan los módulos permitidos para empleados.

## Mini manual de uso

1. Inicia sesión con una cuenta autorizada. El menú muestra los módulos a los que tienes acceso.
2. Antes de registrar vehículos, crea los modelos correspondientes en **Modelos**.
3. Registra clientes, proveedores y repuestos según las operaciones del dealer.
4. Usa **Compras de repuestos** para agregar unidades al inventario y **Ventas de repuestos** para descontarlas.
5. En **Ventas de vehículos**, selecciona el cliente y los vehículos vendidos. La venta actualiza las existencias y genera su factura.
6. Registra en **Garantías** y **Seguros** las coberturas asociadas a una venta y revisa sus fechas desde el panel.
7. Un administrador puede crear empleados y ajustar sus accesos en **Roles y permisos**.

## Acceso para revisar el proyecto

Completa estos campos con las credenciales que quieras entregar:

| Usuario o correo | Clave |
| --- | --- |
| admin1@gmail.com | Admin1. |

## Requisitos y ejecución

- SDK de .NET 10.
- SQL Server accesible desde la aplicación.
- Una cadena de conexión configurada con la clave `ConnectionStrings:SqlConStr`.

Desde la raíz del repositorio, restaura y ejecuta la aplicación web:

```bash
dotnet restore DLeon.sln
dotnet run --project AP1_GestorDealer_ProyectoFinal.csproj
```

En desarrollo, puedes guardar la cadena de conexión con User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:SqlConStr" "<cadena-de-conexion>" --project AP1_GestorDealer_ProyectoFinal.csproj
```

Al iniciar la aplicación web, el servicio de inicio aplica las migraciones de Entity Framework y prepara los roles. Para crear automáticamente el usuario administrador inicial, configura también `Identity:AdminEmail` e `Identity:AdminPassword` en la configuración local antes de iniciar.

La API se ejecuta por separado:

```bash
dotnet run --project DLeon.Api/DLeon.Api.csproj
```

La referencia de Scalar queda en `/scalar/v1` y el documento OpenAPI en `/openapi/v1.json`. La API necesita recibir también una cadena de conexión bajo `ConnectionStrings:SqlConStr`.

## Diagrama de la base de datos

Vista general del esquema:

![Vista general del diagrama de base de datos](docs/diagrama-bd/vista-general.png)

<details>
<summary>Operaciones de vehículos y repuestos</summary>

**Parte 1**

![Diagrama de operaciones, parte 1](docs/diagrama-bd/operaciones-parte-1.png)

**Parte 2**

![Diagrama de operaciones, parte 2](docs/diagrama-bd/operaciones-parte-2.png)

**Parte 3**

![Diagrama de operaciones, parte 3](docs/diagrama-bd/operaciones-parte-3.png)

</details>

<details>
<summary>Usuarios, roles y chat</summary>

**Usuarios y roles**

![Tablas de usuarios y roles](docs/diagrama-bd/usuarios-roles.png)

**Chat y participantes**

![Tablas de chat y participantes](docs/diagrama-bd/chat-y-participantes.png)

</details>

<details>
<summary>Historial de migraciones</summary>

![Tabla del historial de migraciones](docs/diagrama-bd/migraciones.png)

</details>

## Video demostrativo

[![Ver el video demostrativo en YouTube](https://img.youtube.com/vi/vWIa-K0tE8s/hqdefault.jpg)](https://www.youtube.com/watch?v=vWIa-K0tE8s)

## Proyectos incluidos

- `AP1_GestorDealer_ProyectoFinal.csproj`: interfaz web Blazor y autenticación.
- `DLeon.Api`: controladores Web API y Scalar.
- `DLeon.Services`: lógica de negocio y acceso a datos.
- `DLeon.Data`: modelos, contexto y migraciones de Entity Framework.
- `DLeon.Tests`: pruebas automatizadas de los services.
- `SignalR`: comunicación de actualizaciones de inventario y modelos.
