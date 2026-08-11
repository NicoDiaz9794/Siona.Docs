# Siona.Docs – Generador de Documentos Automáticos

Siona.Docs es un microservicio basado en **Azure Functions (.NET 8)** diseñado para generar documentos **PDF** y **DOCX** de forma dinámica utilizando secciones estructuradas o plantillas predefinidas.
El servicio integra almacenamiento en **Azure Blob Storage**, metadatos en **Azure Cosmos DB** y un patrón extensible basado en **Fabric**.

## Estado del Proyecto

- Versión vigente: **1.0.0**
- Fecha de estado: **11/05/2026**

## Política de Versionado

Este repositorio adopta **Versionado Semántico 2.0.0**.

- **MAYOR (X.0.0):** cambios incompatibles con versiones anteriores.
- **MENOR (0.X.0):** nueva funcionalidad compatible con versiones anteriores.
- **PARCHE (0.0.X):** correcciones compatibles sin introducir nuevas funcionalidades.

## Características

- Generación de documentos PDF y DOCX
- Soporte para encabezados, párrafos, listas y tablas
- Plantillas reutilizables mediante fábrica
- Renderizadores especializados por plantilla
- Integración con Blob Storage y Cosmos DB
- Arquitectura extensible basada en Fabric

## Tecnologías Principales

- .NET 8.0
- Azure Functions v4
- iText (PDF)
- OpenXML SDK (DOCX)
- Azure Blob Storage
- Azure Cosmos DB

## Estructura del Proyecto

```cmd
Siona.Docs/
├── .github/
├── .vs/
├── Siona.Docs/
│   ├── bin/
│   ├── Fonts/
│   ├── Functions/
│   ├── Interfaces/
│   ├── Models/
│   ├── obj/
│   ├── Properties/
│   ├── Services/
│   ├── Templates/
│   │   ├── Blank/
│   │   ├── ClPt/
│   │   └── ClTaX/
│   └── Utils/
```

## Instalación Local

```bash
git clone <repository-url>
cd Siona.Docs
dotnet restore
dotnet build
func start
```

## Endpoints

### POST `/api/GenerateDocument`

#### Solicitud (secciones dinámicas)

```json
{
  "tl": "Título del Documento",
  "auth": "Autor",
  "fmt": "pdf",
  "sect": [
    { "ty": "h", "txt": "Encabezado" },
    { "ty": "p", "txt": "Párrafo de contenido" },
    { "ty": "ls", "itms":
      [
        {
          "tls":"A. Titulo",
          "bls":"Body"
        },
        {
          "tls":"B. Titulo",
          "bls":"Body"
        }
      ]
    },
    {
      "ty":"t",
      "cols":["TITLE COL 1","TIT COL 2"],
      "rws":[["Data col 1","Data col 2"]]
    }
  ]
}
```

#### Respuesta

```json
{
  "message": "Document generated successfully",
  "downloadUrl": "https://storage.blob.core.windows.net/documents/file.pdf",
  "fileName": "document_timestamp.pdf"
}
```

## Extensibilidad

### Para agregar una nueva plantilla

1. Crear carpeta en `Templates/Nombre/`
2. Implementar `NombreTemplate.cs`
3. Crear generadores PDF y DOCX
4. Registrar la plantilla en `DocumentTemplateFactory`
