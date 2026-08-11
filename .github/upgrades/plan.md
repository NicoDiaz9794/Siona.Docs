# .NET 10 Upgrade Plan for Siona.Docs

## Tabla de Contenidos
- [1. Executive Summary](#1-executive-summary)
- [2. Migration Strategy](#2-migration-strategy)
- [3. Detailed Dependency Analysis](#3-detailed-dependency-analysis)
- [4. Project-by-Project Plans](#4-project-by-project-plans)
- [5. Risk Management](#5-risk-management)
- [6. Testing & Validation Strategy](#6-testing--validation-strategy)
- [7. Complexity & Effort Assessment](#7-complexity--effort-assessment)
- [8. Source Control Strategy](#8-source-control-strategy)
- [9. Success Criteria](#9-success-criteria)

---

## 1. Executive Summary

**Estrategia seleccionada:**
**All-At-Once Strategy** – Todos los cambios se aplicarán de forma atómica y simultánea.

**Resumen:**
- 1 proyecto (Siona.Docs.csproj) – Azure Functions, SDK-style
- Actualización de net8.0 a net10.0
- 2 paquetes NuGet requieren actualización
- 1 cambio de comportamiento detectado (System.Uri)
- Sin dependencias ni dependientes
- Complejidad baja, impacto mínimo en el código (<1% LOC)

**Clasificación de complejidad:**
- Simple: solo un proyecto, sin dependencias, bajo riesgo, pocos paquetes a actualizar
- Estrategia: actualización atómica (All-At-Once)

**Problemas críticos:**
- Cambios de comportamiento en System.Uri
- Requiere actualización de Microsoft.Azure.Functions.Worker y Worker.Sdk

**Enfoque recomendado:**
- Actualizar framework y paquetes en una sola operación
- Validar cambios de comportamiento
- Pruebas completas tras la actualización

**Iteración utilizada:**
- Plan generado en 2 iteraciones principales (esqueleto y detalle)

---

## 2. Migration Strategy

### Estrategia: All-At-Once

- Todos los cambios se aplican en una sola fase atómica.
- Se actualiza el TargetFramework a net10.0 y los paquetes NuGet recomendados en la misma operación.
- No existen dependencias entre proyectos, por lo que no hay fases adicionales.
- Se validan los cambios de comportamiento y se ejecutan pruebas al final.

**Ventajas:**
- Rápida ejecución y menor complejidad.
- Menor riesgo de inconsistencias intermedias.

**Consideraciones:**
- Requiere pruebas exhaustivas tras la actualización.
- Validar el comportamiento de System.Uri y Azure Functions tras el cambio de versión.

---

## 3. Detailed Dependency Analysis

- Solo existe un proyecto: Siona.Docs.csproj
- No hay dependencias ni dependientes.
- Todos los cambios se pueden aplicar de forma simultánea.
- El grafo de dependencias es trivial (proyecto único, sin relaciones).

---

## 4. Project-by-Project Plans

### Siona.Docs\Siona.Docs.csproj

**Estado actual:**
- TargetFramework: net8.0
- Paquetes NuGet: 11 (2 requieren actualización)
- Cambios de comportamiento: System.Uri
- Tipo: Azure Functions, SDK-style

**Estado objetivo:**
- TargetFramework: net10.0
- Paquetes NuGet actualizados:
  - Microsoft.Azure.Functions.Worker: 2.50.0 ? 2.51.0
  - Microsoft.Azure.Functions.Worker.Sdk: 2.0.6 ? 2.0.7

**Pasos de migración:**
1. Actualizar el TargetFramework a net10.0 en el archivo .csproj.
2. Actualizar los paquetes NuGet recomendados a las versiones indicadas.
3. Validar y ajustar el uso de System.Uri según los cambios de comportamiento documentados para .NET 10.
4. Verificar compatibilidad y configuración de Azure Functions V2 y Application Insights.
5. Compilar el proyecto y corregir cualquier error de compilación.
6. Ejecutar pruebas funcionales y de integración.

**Checklist de validación:**
- [ ] El proyecto compila sin errores ni advertencias.
- [ ] Todas las pruebas pasan correctamente.
- [ ] No hay advertencias de compatibilidad ni vulnerabilidades.
- [ ] El comportamiento de System.Uri es el esperado.
- [ ] Azure Functions funciona correctamente en el entorno de destino.

---

## 5. Risk Management

| Riesgo | Nivel | Descripción | Mitigación |
| :--- | :---: | :--- | :--- |
| Cambios en System.Uri | Medio | Puede afectar la manipulación de URLs | Revisar y probar todos los usos de System.Uri |
| Actualización de paquetes NuGet | Bajo | Posibles cambios menores en APIs | Validar cambios en documentación y ejecutar pruebas |
| Azure Functions V2 | Bajo | Cambios en modelo de ejecución | Validar configuración y pruebas end-to-end |

No se identifican vulnerabilidades de seguridad ni dependencias críticas.

---

## 6. Testing & Validation Strategy

- Compilar el proyecto tras la actualización.
- Ejecutar todas las pruebas unitarias y de integración.
- Validar el comportamiento de System.Uri en los escenarios relevantes.
- Probar el despliegue y ejecución de Azure Functions en un entorno de pruebas.
- Revisar logs y Application Insights para detectar errores o advertencias.

---

## 7. Complexity & Effort Assessment

| Proyecto | Complejidad | Paquetes a actualizar | Cambios esperados |
| :--- | :---: | :---: | :--- |
| Siona.Docs.csproj | Baja | 2 | Cambios mínimos en código, actualización de framework y paquetes |

- El esfuerzo es bajo debido a la simplicidad del proyecto y la baja cantidad de cambios requeridos.

---

## 8. Source Control Strategy

- Utilizar la rama davidcapera/17769-upgrade-net10 para todos los cambios.
- Realizar un solo commit atómico con todos los cambios de framework y paquetes.
- Incluir mensaje de commit descriptivo: "Upgrade to .NET 10, update NuGet packages, validate System.Uri and Azure Functions."
- Solicitar revisión de código antes de fusionar a la rama principal.

---

## 9. Success Criteria

- El proyecto compila y ejecuta correctamente en .NET 10.
- Todos los paquetes NuGet están actualizados según lo recomendado.
- Todas las pruebas pasan sin errores.
- No existen advertencias ni vulnerabilidades.
- El comportamiento de System.Uri y Azure Functions es correcto.
- El código está revisado y fusionado en la rama principal.
