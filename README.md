<div align="center">

# ADVA
### Sistema de gestión comercial | Commercial Management System

**Aplicación de escritorio para la gestión de empleados, productos, inventario y ventas.**

[![C#](https://img.shields.io/badge/C%23-.NET-68217A?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/winforms/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)](https://dotnet.microsoft.com/)
[![Microsoft Access](https://img.shields.io/badge/Database-Microsoft%20Access-A4373A?logo=microsoftaccess&logoColor=white)](https://www.microsoft.com/microsoft-365/access)

</div>

---

## 🇪🇸 Español

## Descripción

**ADVA** es una aplicación de escritorio desarrollada en C# con Windows Forms para centralizar operaciones de gestión comercial. El sistema permite administrar empleados, consultar productos, controlar movimientos de inventario y registrar ventas mediante una interfaz gráfica conectada a una base de datos Microsoft Access.

El proyecto integra operaciones de lectura y actualización de datos, validaciones de entrada, generación de reportes y visualización gráfica de existencias.

## Funcionalidades principales

### Gestión de empleados
- Alta de empleados con datos personales, sueldo, fecha de nacimiento y profesión.
- Consulta y listado de empleados registrados.
- Modificación de información existente.
- Baja de empleados.
- Verificación de DNI para evitar registrar un documento ya existente.
- Exportación del listado de empleados a formato CSV.

### Gestión de productos e inventario
- Consulta de productos y sus datos asociados.
- Visualización de las cantidades disponibles y precios.
- Incremento y decremento de existencias.
- Gráfico de columnas para visualizar el stock por producto.

### Gestión de ventas
- Selección de productos desde un `ComboBox`.
- Cálculo del importe según el precio y la cantidad ingresada.
- Registro de ventas con producto, cantidad, importe total y fecha.
- Actualización del inventario asociada al registro de la venta.
- Uso de transacciones (`OleDbTransaction`) para agrupar el registro de la venta y la modificación del stock.
- Generación de un reporte de ventas mediante las herramientas de impresión de Windows Forms.

## Tecnologías y herramientas

| Tecnología | Uso en el proyecto |
|---|---|
| C# | Lenguaje principal de desarrollo. |
| Windows Forms | Construcción de la interfaz gráfica de escritorio. |
| .NET Framework 4.7.2 | Plataforma de ejecución. |
| Microsoft Access (`.accdb`) | Almacenamiento de la información. |
| ADO.NET / OleDb | Conexión y operaciones con la base de datos. |
| `DataSet` y `DataTable` | Carga y manipulación de datos en memoria. |
| `OleDbDataAdapter` y `OleDbCommandBuilder` | Actualización de datos mediante adaptadores. |
| Windows Forms DataVisualization | Gráfico de existencias por producto. |
| `PrintDocument` | Preparación e impresión del reporte de ventas. |
| `SaveFileDialog` y `StreamWriter` | Selección de destino y generación del reporte CSV. |

## Capturas de pantalla

Las siguientes imágenes muestran las principales pantallas de la aplicación.

### Pantalla principal

![Pantalla principal de ADVA](imagenes/inicio.jpg)

### Gestión de empleados

| Alta de empleados | Consulta de empleados |
|---|---|
| ![Alta de empleados](imagenes/agregar_Empleado.jpg) | ![Consulta de empleados](imagenes/consulta_empleado.jpg) |

| Modificación de empleados | Baja de empleados |
|---|---|
| ![Modificación de empleados](imagenes/modificar_Empleado.jpg) | ![Baja de empleados](imagenes/baja_Empleado.jpg) |

### Inventario y ventas

| Gestión de stock | Registro de ventas |
|---|---|
| ![Gestión de stock y gráfico](imagenes/Stock.jpg) | ![Registro de ventas](imagenes/venta.jpg) |

## Organización del código

El proyecto organiza la lógica en clases y formularios de Windows Forms.

### Clases principales

| Clase | Responsabilidad |
|---|---|
| `clsConexion` | Centraliza los objetos de conexión, comando y adaptador OleDb, junto con la cadena de conexión. |
| `clsProcesos` | Contiene operaciones relacionadas con empleados: alta, modificación, consulta, eliminación, listado y reporte. |
| `clsProfesion` | Obtiene profesiones y permite identificar la descripción asociada a un identificador. |
| `clsProducto` | Consulta y carga productos en controles de selección. |
| `clsStock` | Consulta existencias, modifica cantidades, obtiene precios y carga el gráfico de stock. |
| `clsVenta` | Registra ventas y prepara el reporte para impresión. |

### Formularios principales

- `frmInicio`: pantalla principal y navegación entre módulos.
- `frmAltaEmpleado`: registro de empleados.
- `frmBajaEmpleados`: eliminación de empleados.
- `frmModificarCli`: modificación de datos de empleados.
- `frmConsultaEmpelados`: consulta y exportación del listado de empleados.
- `frmStock`: consulta, actualización y visualización gráfica del inventario.
- `frmVenta`: registro de ventas y acceso al reporte impreso.
- `frmAcercaDe`: información de la aplicación.

> **Nota sobre la estructura:** los nombres de formularios y clases se mantienen tal como aparecen en el código fuente del proyecto.

## Configuración y ejecución

### Requisitos

- Windows.
- Visual Studio con soporte para proyectos de Windows Forms sobre .NET Framework.
- .NET Framework 4.7.2.
- Microsoft Access Database Engine compatible con la arquitectura del proceso.
- Base de datos `empleados.accdb`.

### Pasos

1. Clonar o descargar este repositorio.
2. Abrir `AdvaProyecto.sln` con Visual Studio.
3. Comprobar que la base de datos `empleados.accdb` esté disponible en la ruta esperada por la cadena de conexión.
4. Verificar la instalación del proveedor `Microsoft.ACE.OLEDB.12.0`.
5. Revisar la plataforma de compilación del proyecto y utilizar una arquitectura compatible con el proveedor OLE DB instalado.
6. Compilar y ejecutar la aplicación desde Visual Studio.

### Conexión a la base de datos

La aplicación utiliza actualmente una cadena de conexión basada en una ruta relativa:

```csharp
Provider=Microsoft.ACE.OLEDB.12.0;Data Source=empleados.accdb
```

Por este motivo, la ubicación de `empleados.accdb` debe coincidir con el directorio de trabajo desde el que se ejecuta la aplicación. Si se ejecuta desde `bin\Debug` o `bin\Release`, puede ser necesario copiar la base de datos a ese directorio o ajustar la ruta de conexión.

## Conceptos aplicados

Durante el desarrollo se trabajó con los siguientes conceptos:

- Programación orientada a objetos mediante clases, atributos y propiedades.
- Separación de funcionalidades en clases y formularios.
- Operaciones CRUD sobre datos persistidos.
- Vinculación de datos con controles de Windows Forms.
- Lectura y actualización de información mediante ADO.NET.
- Validación de datos ingresados por el usuario.
- Manejo de excepciones.
- Transacciones para coordinar operaciones relacionadas con ventas e inventario.
- Generación de archivos CSV.
- Impresión de reportes.
- Representación gráfica de información mediante un gráfico de columnas.

## Alcance y posibles mejoras

El proyecto constituye una implementación funcional de gestión comercial con Windows Forms y Microsoft Access. Como evolución técnica, se pueden considerar las siguientes mejoras:

- Centralizar la apertura y liberación de conexiones mediante `using`.
- Separar la lógica de acceso a datos de la lógica de interfaz.
- Incorporar consultas parametrizadas donde corresponda.
- Reforzar las validaciones de cantidades, importes y disponibilidad de stock.
- Mejorar el tratamiento y registro de errores.
- Externalizar la configuración de la cadena de conexión.
- Incorporar pruebas automatizadas para las operaciones principales.

---

## 🇬🇧 English

## Overview

**ADVA** is a desktop application developed in C# using Windows Forms to support commercial management operations. It provides features for employee administration, product lookup, inventory control, and sales registration through a graphical interface connected to a Microsoft Access database.

The application combines data retrieval and update operations, input validation, report generation, and graphical inventory visualization.

## Main features

### Employee management
- Register employees with personal information, salary, date of birth, and profession.
- Browse and list registered employees.
- Update existing employee information.
- Delete employee records.
- Check DNI values to avoid registering an already-used document number.
- Export employee lists to CSV format.

### Products and inventory management
- Retrieve product information.
- Display available stock quantities and prices.
- Increase or decrease inventory quantities.
- Display inventory levels in a column chart.

### Sales management
- Select products using a `ComboBox`.
- Calculate the total amount based on product price and entered quantity.
- Register sales with product, quantity, total amount, and date.
- Update inventory as part of the sales process.
- Use `OleDbTransaction` to group the sale registration and inventory update operations.
- Generate a sales report using Windows Forms printing components.

## Technologies

| Technology | Purpose |
|---|---|
| C# | Main programming language. |
| Windows Forms | Desktop graphical user interface. |
| .NET Framework 4.7.2 | Application runtime platform. |
| Microsoft Access (`.accdb`) | Data storage. |
| ADO.NET / OleDb | Database connectivity and data operations. |
| `DataSet` and `DataTable` | In-memory data handling. |
| `OleDbDataAdapter` and `OleDbCommandBuilder` | Data retrieval and updates. |
| Windows Forms DataVisualization | Inventory chart. |
| `PrintDocument` | Sales report printing. |
| `SaveFileDialog` and `StreamWriter` | CSV report creation. |

## Code organization

The application separates its main operations into classes and Windows Forms screens.

### Main classes

| Class | Responsibility |
|---|---|
| `clsConexion` | Holds the OleDb connection, command, data adapter, and connection string. |
| `clsProcesos` | Employee operations: registration, update, lookup, deletion, listing, and reporting. |
| `clsProfesion` | Loads professions and retrieves a profession description by identifier. |
| `clsProducto` | Retrieves products and loads them into selection controls. |
| `clsStock` | Retrieves and updates stock, gets product prices, and builds the inventory chart. |
| `clsVenta` | Registers sales and prepares the printable sales report. |

### Main forms

- `frmInicio`: main screen and navigation.
- `frmAltaEmpleado`: employee registration.
- `frmBajaEmpleados`: employee deletion.
- `frmModificarCli`: employee information update.
- `frmConsultaEmpelados`: employee listing and CSV export.
- `frmStock`: inventory lookup, updates, and chart.
- `frmVenta`: sales registration and printable report.
- `frmAcercaDe`: application information.

## Setup and execution

### Requirements

- Windows.
- Visual Studio with support for Windows Forms projects targeting .NET Framework.
- .NET Framework 4.7.2.
- Microsoft Access Database Engine compatible with the process architecture.
- The `empleados.accdb` database file.

### Steps

1. Clone or download this repository.
2. Open `AdvaProyecto.sln` in Visual Studio.
3. Make sure `empleados.accdb` is available at the location expected by the connection string.
4. Verify that the `Microsoft.ACE.OLEDB.12.0` provider is installed.
5. Check the project's build platform and use an architecture compatible with the installed OLE DB provider.
6. Build and run the application from Visual Studio.

### Database connection

The application currently uses a relative connection string:

```csharp
Provider=Microsoft.ACE.OLEDB.12.0;Data Source=empleados.accdb
```

Therefore, the database file must be available in the application's working directory. When running from `bin\Debug` or `bin\Release`, the database may need to be copied to that directory or the connection path must be adjusted.

## Concepts demonstrated

- Object-oriented programming with classes, fields, and properties.
- Separation of functionality into classes and Windows Forms.
- CRUD operations on persisted data.
- Data binding with Windows Forms controls.
- Data retrieval and updates with ADO.NET.
- User input validation.
- Exception handling.
- Transactions to coordinate sales and inventory operations.
- CSV file generation.
- Report printing.
- Data visualization through a column chart.

## Scope and potential improvements

This project provides a desktop commercial management implementation using Windows Forms and Microsoft Access. Potential future improvements include:

- Centralizing connection management and disposal with `using`.
- Separating data access logic from the user interface.
- Using parameterized queries where appropriate.
- Strengthening quantity, amount, and stock availability validation.
- Improving error handling and logging.
- Moving the connection string to external configuration.
- Adding automated tests for core operations.

---

<div align="center">

**ADVA — C# Windows Forms Project**

</div>
