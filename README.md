# Logistic Control Center (LCC)

Sistema de gestión logística e industrial desarrollado en .NET 8 para el control, monitoreo y trazabilidad de procesos operacionales.

LCC permite centralizar múltiples procesos de negocio dentro de una única plataforma de escritorio moderna, integrando distintas fuentes de datos y proporcionando herramientas de visualización, control operacional, formularios digitales y generación de documentos.

---

## Descripción General

Logistic Control Center es una aplicación de escritorio multiplataforma construida sobre .NET 8 y Photino.NET.

La solución utiliza una interfaz web embebida basada en HTML, CSS y JavaScript, permitiendo desarrollar experiencias modernas sin depender de frameworks frontend complejos.

Su arquitectura modular facilita la incorporación de nuevos procesos y módulos sin afectar funcionalidades existentes.

---

## Características Principales

* Arquitectura modular escalable
* Aplicación de escritorio multiplataforma
* Procesamiento y visualización de datos en tiempo real
* Integración con múltiples fuentes de datos
* Exportación a Excel
* Formularios digitales
* Generación automática de documentos PDF
* Edición y actualización de registros
* Interfaz SPA basada en HTML, CSS y JavaScript
* Comunicación frontend-backend mediante bridge interno

---

## Tecnologías

### Backend

* C#
* .NET 8
* Photino.NET
* MySQL
* SQL Server
* ClosedXML

### Frontend

* HTML5
* CSS3
* JavaScript (Vanilla JS)

### Documentos

* PDF Generation
* Excel Export

---

## Arquitectura

### Backend

Patrón utilizado:

Handler → Service → Repository

Responsabilidades:

* Recepción de solicitudes
* Validación
* Lógica de negocio
* Acceso a datos
* Integraciones externas

### Frontend

Arquitectura SPA:

* Vistas dinámicas
* Módulos independientes
* Componentes reutilizables
* Comunicación mediante bridge interno

### Comunicación

Frontend → Bridge → Router → Handler → Service → Repository → Base de Datos

---

## Estructura General

```text
LogisticControlCenter/

src/
├── Backend/
│   ├── Config/
│   ├── Modules/
│   ├── Repositories/
│   ├── Services/
│   └── Program.cs
│
└── UI/
    ├── core/
    ├── modules/
    ├── shared/
    ├── uploads/
    └── index.html

config.example.json
README.md
```

---

## Módulos

La plataforma permite incorporar distintos módulos operacionales según las necesidades del negocio.

Ejemplos:

* Control de consumo
* Gestión de inventario
* Trazabilidad logística
* Gestión de bins
* Gestión de pallets
* Formularios digitales
* Indicadores operacionales
* Exportación de datos
* Integraciones corporativas

La arquitectura permite agregar nuevos módulos de forma independiente.

---

## Formularios Digitales

El sistema incorpora formularios digitales orientados a reemplazar documentos físicos.

Características:

* Formularios responsivos
* Captura de firma táctil
* Almacenamiento centralizado
* Generación automática de PDF
* Historial de registros
* Integración con sistemas externos

---

## Configuración

La aplicación utiliza archivos de configuración externos.

Ejemplo:

```json
{
  "Database": {
    "Host": "localhost",
    "Database": "database_name",
    "User": "user",
    "Password": "password"
  }
}
```

No almacenar credenciales reales dentro del repositorio.

---

## Exportación

### Excel

* Exportación mediante ClosedXML
* Archivos generados desde backend

### PDF

* Generación automática de documentos
* Plantillas corporativas
* Soporte para firmas digitales

---

## Instalación

### Requisitos

* .NET 8 SDK
* MySQL
* SQL Server (opcional según módulo)

### Desarrollo

```bash
dotnet run
```

### Publicación Windows

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

### Publicación macOS

```bash
dotnet publish -c Release -r osx-x64 --self-contained true
```

---

## Convenciones

### Backend

Formato estándar de respuesta:

```json
{
  "ok": true,
  "data": {},
  "error": null
}
```

### Frontend

* Sin frameworks externos
* JavaScript modular
* CSS reutilizable
* Componentes desacoplados

---

## Buenas Prácticas

* Separación de responsabilidades
* Arquitectura modular
* Mínimas dependencias externas
* Control consistente de errores
* Optimización de consultas
* Reutilización de componentes
* Escalabilidad horizontal por módulos

---

## Estado del Proyecto

* Plataforma operativa
* Múltiples módulos en producción
* Soporte Windows
* Soporte macOS
* Formularios digitales integrados
* Generación PDF integrada
* Arquitectura preparada para crecimiento

---

## Autor

Diego Carrasco

Desarrollo de soluciones logísticas, industriales y automatización de procesos.
