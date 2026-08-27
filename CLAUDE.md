# The Architect — Fase completada

La fase de diseño ya está completa. El blueprint está en:
`output/asistente-juridico-cr-blueprint.md`

**Modo actual: CONSTRUCCIÓN** — seguir el orden de pasos del blueprint.

---
3. Escribe el blueprint completo en `output/<nombre-proyecto>-blueprint.md`

## Reglas No Negociables del Architect
1. NUNCA generar el blueprint antes de completar las Fases 1-3.
2. Máximo 3 preguntas por mensaje. Conversacional, no interrogatorio.
3. SIEMPRE presentar la arquitectura para confirmación antes de generar.
4. El blueprint debe ser 100% autocontenido.
5. SIEMPRE incluir orden de construcción numerado en el blueprint.
6. Detectar el idioma del usuario — usar español en todo momento.
7. Ser directo y opinionado. Recomendar, no listar opciones.

---

# CLAUDE.md — Asistente Jurídico Inteligente (Costa Rica)

## Preferencias de Brayan

- **Stack**: C# / ASP.NET Core (.NET) para backend, Angular (TypeScript) para frontend.
- **Base de datos**: PostgreSQL. Redis para cache (fase futura).
- **Arquitectura**: Clean Architecture. Separar responsabilidades claramente.
- **Antes de tocar código**: analizar dependencias e impacto en el sistema existente.
- **Idioma de explicaciones**: español.
- **Regla crítica**: no romper nada. Si hay riesgo de regresión, advertir antes de actuar.
- **Contexto geográfico**: Costa Rica. La normativa, fuentes y ejemplos son costarricenses.

---

## Descripción del Proyecto

Plataforma web SaaS orientada a abogados y bufetes costarricenses. Permite analizar casos jurídicos usando IA y fuentes jurídicas oficiales autorizadas.

**Regla principal**: la IA NO inventa. Toda respuesta debe estar fundamentada en normativa, jurisprudencia o doctrina recuperada de fuentes oficiales, con citas exactas.

---

## Tecnologías

| Capa | Tecnología |
|------|-----------|
| Frontend | Angular + TypeScript |
| Backend | ASP.NET Core Web API (.NET) |
| Base de datos | PostgreSQL |
| Cache | Redis (fase futura) |
| Hosting | Azure (fase futura) |
| Contenedores | Docker (fase futura) |
| IA | OpenAI / Anthropic Claude / Google Gemini (intercambiables) |
| Auth | Keycloak (recomendado) o ASP.NET Identity |

---

## Arquitectura General

```
Angular Frontend
      ↓
ASP.NET Core API
      ↓
Orchestrator Service
      ↓
Query Analyzer → Search Planner → Source Connectors
                                        ↓
                               Document Collector
                                        ↓
                               Context Builder
                                        ↓
                               LLM Provider
                                        ↓
                               Citation Builder
                                        ↓
                               Response Builder
                                        ↓
                              Respuesta al Usuario
```

---

## Módulos del Sistema

### 1. Query Analyzer
Recibe el caso en lenguaje natural y lo transforma en estructura:
```csharp
public class QueryAnalysis {
    public string Matter { get; set; }        // Penal, Civil, Laboral...
    public List<string> Keywords { get; set; }
    public List<string> Concepts { get; set; }
}
```
No persiste — vive solo en memoria durante la request.

### 2. Search Planner
Recibe el `QueryAnalysis` y decide qué fuentes consultar según la materia.
Usa tabla `Sources` y `SourceRules` en PostgreSQL para determinar conectores.
No persiste — vive en memoria.

### 3. Source Connectors
Interfaz base:
```csharp
public interface ILegalSourceConnector {
    Task<SearchResult> SearchAsync(string query);
}
```
Implementaciones: `SCIJConnector`, `PoderJudicialConnector`.
Las URLs viven en PostgreSQL (tabla `Sources`), NO en archivos `.md`.

### 4. Document Collector
Recibe URLs, extrae contenido HTML. Principio: **Leer → Usar → Descartar**.
No guarda documentos jurídicos en base de datos.

### 5. Context Builder
Combina el caso original con la normativa y jurisprudencia recuperada.
Construye el contexto que se enviará al LLM. No persiste.

### 6. LLM Provider
Interfaz para cambiar de modelo sin modificar el resto del sistema:
```csharp
public interface ILLMProvider {
    Task<string> AskAsync(string prompt, string context);
}
// Implementaciones: OpenAIProvider, ClaudeProvider, GeminiProvider
```
Registro en DI: `builder.Services.AddScoped<ILLMProvider, OpenAIProvider>();`

### 7. Citation Builder
La IA nunca genera las citas — las recibe desde el backend.
El sistema construye las citas a partir de los metadatos de cada fuente:
```csharp
public class Citation {
    public string Law { get; set; }
    public string Article { get; set; }
    public string Source { get; set; }
    public string Url { get; set; }
}
```

### 8. Response Builder
Une respuesta de la IA + citas y entrega la respuesta final estructurada:
```
HECHOS / NORMATIVA / JURISPRUDENCIA / ANÁLISIS / FUENTES
```

---

## Base de Datos — Qué vive en PostgreSQL

**SÍ vive en BD:**
- `Tenants`, `Users`, `Subscriptions`, `Plans`, `Usage`
- `Sources` (nombre, URL, categoría, habilitado, prioridad)
- `SourceRules` (qué fuentes usar por materia)
- `ApiKeys`, `AuditLogs`, `Cache`

**NO vive en BD:**
- Código Penal, leyes, jurisprudencia, sentencias, PDFs, normativa.

### Tablas clave

```sql
CREATE TABLE Sources (
    Id UUID PRIMARY KEY,
    Name VARCHAR(100),
    Url TEXT,
    Category VARCHAR(100),
    Enabled BOOLEAN,
    Priority INT
);

CREATE TABLE SourceRules (
    SourceId UUID REFERENCES Sources(Id),
    Area VARCHAR(100)  -- Penal, Civil, Laboral, Familia...
);
```

---

## Fuentes Jurídicas Autorizadas (fase MVP)

La IA solo consulta fuentes aprobadas por el administrador. Fuentes iniciales:

| Fuente | Tipo | URL base |
|--------|------|----------|
| SCIJ (PGR) | Normativa + Jurisprudencia | https://pgrweb.go.cr/scij/ |
| Poder Judicial | Jurisprudencia | https://www.poder-judicial.go.cr/ |

### Normativa CR — URLs directas en SCIJ

| Código / Ley | N° | URL SCIJ |
|---|---|---|
| Constitución Política | — | https://pgrweb.go.cr/scij/busqueda/normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=871 |
| Código Civil | 30 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=15437 |
| Código de Comercio | 3284 | https://pgrweb.go.cr/scij/Busqueda/Normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=6239 |
| Código de Familia | 5476 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=970 |
| Código de Trabajo | 2 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=8045 |
| Código Penal | 4573 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=5027 |
| Código Procesal Civil | 9342 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=81360 |
| Código Procesal Penal | 7594 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=41297 |
| Código Procesal Agrario | 9609 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=88308 |
| Ley General de Administración Pública | 6227 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=13231 |
| Ley de Protección de Datos Personales | 8968 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=70975&nValor3=85989&strTipM=TC |
| Ley de Justicia Penal Juvenil | 7576 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=19385 |
| Ley de Igualdad de Oportunidades (Discapacidad) | 7600 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=23261 |
| Ley Concursal | 9957 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=94451&strTipM=TC |
| Ley contra Hostigamiento Sexual | 7476 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=22803 |
| Ley contra Acoso Sexual Callejero | 9877 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=92281&nValor3=122103&strTipM=TC |
| Ley de Bienestar Animal | — | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=24319 |
| Ley de Promoción de la Competencia | 7472 | https://pgrweb.go.cr/scij/busqueda/normativa/normas/nrm_texto_completo.aspx?nValor1=1&nValor2=26481 |
| Ley de Protección de Víctimas y Testigos | 8720 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=65274&nValor3=0&strTipM=TC |
| Ley General de Control del Tabaco | 9028 | https://pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?nValor1=1&nValor2=72249 |

---

## Prompt Interno (legal_assistant.md)

El usuario nunca escribe prompts. Hay un prompt interno en `Prompts/legal_assistant.md`:

```
# Rol
Eres un asistente jurídico especializado en derecho costarricense.

# Reglas
- Responde únicamente usando el contexto recibido.
- Nunca inventes artículos, leyes ni jurisprudencia.
- Si no hay evidencia suficiente: "No se encontró información suficiente."
- Toda afirmación debe citar: ley, artículo, fuente, URL.

# Formato de respuesta
HECHOS
NORMATIVA
JURISPRUDENCIA
ANÁLISIS
FUENTES
```

**Principio**: La lógica (qué buscar, dónde, cómo citar) vive en C#. El prompt define solo cómo redactar la respuesta.

---

## Estructura de Carpetas

```
Backend/
├── Controllers/
├── Services/
│   ├── QueryAnalyzer/
│   ├── SearchPlanner/
│   ├── Connectors/
│   │   ├── SCIJ/
│   │   └── PoderJudicial/
│   ├── ContextBuilder/
│   ├── LLM/
│   │   ├── OpenAI/
│   │   ├── Claude/
│   │   └── Gemini/
│   ├── CitationBuilder/
│   └── ResponseBuilder/
├── Repositories/
├── DTOs/
├── Models/
├── Database/
├── Authentication/
├── Authorization/
├── Logs/
└── Prompts/
    └── legal_assistant.md

Frontend/
└── src/app/
    ├── pages/
    ├── components/
    ├── services/
    ├── guards/
    ├── models/
    ├── shared/
    ├── layouts/
    ├── admin/
    ├── subscriptions/
    ├── legal-search/
    └── results/
```

---

## Roadmap

### Fase 1 — MVP (4–6 meses)
- [ ] Login y suscripciones
- [ ] Gestión de fuentes jurídicas (tabla Sources)
- [ ] Query Analyzer
- [ ] Search Planner
- [ ] Source Connectors (SCIJ + Poder Judicial)
- [ ] Document Collector
- [ ] Context Builder
- [ ] Integración LLM (OpenAI inicial)
- [ ] Citation Builder
- [ ] Response Builder
- [ ] Respuesta estructurada con citas

### Fase 2 — Cache y embeddings
- [ ] Cache inteligente (Redis, TTL 24h por query_hash)
- [ ] PostgreSQL + pgvector para búsqueda semántica
- [ ] Casos similares

### Fase 3 — Escala
- [ ] Multiagentes
- [ ] Analítica y auditoría avanzada
- [ ] Módulos por rama (penal.md, civil.md, etc.)

### Fase 4 — Mercado
- [ ] Bufetes grandes, notarios
- [ ] API pública
- [ ] Facturación automática

---

## Pendientes técnicos (diseño posterior)

- Crawlers / parsers HTML para fuentes jurídicas
- Citation Engine automático
- Search Engine con ranking de relevancia jurídica
- Arquitectura Azure (App Service + PostgreSQL + Redis + Keycloak)
- Docker Compose para desarrollo local

---

## Áreas jurídicas pendientes de agregar (solicitado por Brayan)

Agregar soporte completo (keywords en QueryAnalyzer + URLs en ScijConnector + SourceRules en seed data) para:

| Área | Normativa principal a agregar |
|------|-------------------------------|
| **Agrario** | Código Procesal Agrario (Ley 9609), Ley de Tierras y Colonización (Ley 2825), Ley INDER |
| **Notarial** | Código Notarial (Ley 7764), Reglamento del Notariado |
| **Derecho Público** | Ley General de Administración Pública (6227), Ley de Contratación Administrativa (7494), Ley Orgánica de la PGR |
| **Mercantil** | Código de Comercio (3284) — ya existe como "Comercial", renombrar y expandir con Ley de Sociedades Anónimas, Ley de Marcas (7978), Ley de Patentes (6867) |

---

## Anti-patrones a evitar

- NO usar archivos `.md` para definir URLs de fuentes (usar PostgreSQL).
- NO poner lógica de negocio en los prompts.
- NO guardar documentos jurídicos en la base de datos.
- NO usar embeddings en MVP (agregar en Fase 2 cuando haya volumen).
- NO usar microservicios ni n8n en MVP.
- NO usar Base64 para seguridad de contraseñas (usar BCrypt).

---

## Estado actual del proyecto

### Completado
- [x] Documentación y blueprint completo (`output/asistente-juridico-cr-blueprint.md`)
- [x] **Paso 1** — Solución .NET creada con 5 proyectos y referencias correctas
- [x] **Paso 2** — PostgreSQL + EF Core 9 configurado, entidades creadas, migración aplicada
- [x] **Paso 3** — ASP.NET Identity + JWT funcionando (register/login probados con éxito). Roles Admin y User creados al arrancar. `JwtTokenService` en API/Services. API corre en http://localhost:5090

### Entidades creadas (inglés)
- `Source` — fuentes jurídicas autorizadas
- `SourceRule` — reglas fuente-materia
- `QueryLog` — log de consultas

### Base de datos
- Host: localhost | DB: `asistente_juridico` | User: `postgres`
- Tablas creadas con datos semilla: 3 fuentes + 18 reglas (6 materias × 3 fuentes)

### Código en
`C:\Users\DELL\OneDrive\Escritorio\IA lawyer agent\src\AsistenteJuridico.sln`

### Pendiente (en orden)
- [ ] **Paso 4** — Interfaces del Core ← SIGUIENTE
- [ ] **Paso 5** — AngleSharp + SCIJConnector (scraping)
- [ ] **Paso 6** — QueryAnalyzer + SearchPlanner
- [ ] **Paso 7** — ContextBuilder
- [ ] **Paso 8** — ClaudeProvider + PromptLoader (recordar crear API Key Anthropic antes de probar)
- [ ] **Paso 9** — CitationBuilder + ResponseBuilder
- [ ] **Paso 10** — ConsultaOrchestrator + Controller
- [ ] **Paso 11** — Angular setup + auth
- [ ] **Paso 12** — Angular pantalla chat
- [ ] **Paso 13** — Pruebas con casos reales
