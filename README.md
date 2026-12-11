# Nexus API · Registro de estudiantes en un programa de créditos

API web en **.NET 10** con **arquitectura hexagonal (puertos y adaptadores)** que resuelve la prueba técnica
*"Aplicación para registro de estudiantes"*: CRUD de registro en línea, adhesión a un programa de créditos,
inscripción de materias con sus reglas y consultas entre estudiantes.

Incluye los scripts de base de datos para **SQL Server** y **MySQL**, pruebas automatizadas (unitarias,
de integración y de arquitectura) y Docker Compose.

---

## 1. Requerimientos y cómo se cumplen

| # | Requerimiento | Implementación |
|---|---|---|
| 1 | CRUD para el registro en línea | `POST/GET/PUT/DELETE /api/students` · casos de uso `Register/Get/Update/DeleteStudent` |
| 2 | El estudiante se adhiere a un programa de créditos | `Student.CreditProgramId` (obligatorio, FK `FK_Students_CreditPrograms`) · `GET /api/programs` |
| 3 | Existen 10 materias | Datos de referencia (`02_seed.sql` y `CatalogSeed`) · `GET /api/subjects` |
| 4 | Cada materia equivale a 3 créditos | `AcademicRules.CreditsPerSubject = 3` · `CHECK (Credits = 3)` en `Subjects` |
| 5 | El estudiante solo puede seleccionar 3 materias | `Student.EnrollIn/ReplaceSubjects` → error `student.max_subjects_exceeded` · concurrencia optimista (`Students.Version`) |
| 6 | 5 profesores que dictan 2 materias cada uno | `Subjects.ProfessorId` (FK) · datos de referencia · `GET /api/professors` |
| 7 | No puede tener clases con el mismo profesor | Dominio → `student.same_professor` · índice único `UX_Enrollments_StudentId_ProfessorId` + FK compuesta `(SubjectId, ProfessorId)` |
| 8 | Cada estudiante puede ver en línea los registros de otros | `GET /api/students` (paginado y con búsqueda): nombre, programa, materias, profesores y créditos, **sin** correo ni documento |
| 9 | Ver solo el nombre de los compañeros de cada clase | `GET /api/students/{id}/classmates`: por cada materia, una lista de **nombres** |

Las reglas 5 y 7 viven en el **dominio** (`Student`), y la base de datos las vuelve a proteger. Así se cumplen aunque
lleguen peticiones simultáneas o alguien inserte datos por fuera de la API.

---

## 2. Arquitectura hexagonal

```mermaid
flowchart LR
    subgraph Driving["Adaptadores primarios (driving)"]
        API["Nexus.Api<br/>Controladores REST · ProblemDetails · OpenAPI"]
    end

    subgraph Core["Hexágono (núcleo)"]
        direction TB
        IN["Puertos de entrada<br/>IRegisterStudentUseCase, ISelectSubjectsUseCase, ..."]
        UC["Casos de uso<br/>Nexus.Application"]
        DOM["Dominio<br/>Student · Enrollment · Subject · Professor · CreditProgram<br/>Nexus.Domain"]
        OUT["Puertos de salida<br/>IStudentRepository, ISubjectRepository,<br/>IStudentReadRepository, IUnitOfWork, ..."]
        IN --> UC --> DOM
        UC --> OUT
    end

    subgraph Driven["Adaptadores secundarios (driven)"]
        EF["Nexus.Infrastructure<br/>EF Core: SQL Server · MySQL · SQLite"]
    end

    DB[(Base de datos)]

    API --> IN
    EF -. implementa .-> OUT
    EF --> DB
```

**Regla de dependencias:** todo apunta hacia el núcleo. `Domain` no depende de nada, `Application` solo depende de
`Domain`, e `Infrastructure` y `Api` dependen de `Application`. `Nexus.Architecture.Tests` lo verifica en cada
ejecución de las pruebas.

```
nexus-api/
├── src/
│   ├── Nexus.Domain/            # Entidades, objetos de valor, reglas (AcademicRules) y errores de negocio
│   ├── Nexus.Application/       # Puertos (Ports/In, Ports/Out), casos de uso, DTOs y validadores
│   ├── Nexus.Infrastructure/    # Adaptador de persistencia EF Core (repositorios, consultas, UoW, seed)
│   └── Nexus.Api/               # Adaptador REST y raíz de composición (Program.cs)
├── tests/
│   ├── Nexus.Domain.Tests/          # Reglas de negocio del agregado Student
│   ├── Nexus.Application.Tests/     # Casos de uso con dobles de prueba de los puertos
│   ├── Nexus.Api.IntegrationTests/  # API completa por HTTP sobre SQLite en memoria
│   └── Nexus.Architecture.Tests/    # Reglas de dependencia del hexágono
├── database/
│   ├── sqlserver/  01_schema.sql · 02_seed.sql · 03_app_user.sql · 04_sample_queries.sql
│   └── mysql/      01_schema.sql · 02_seed.sql · 03_app_user.sql · 04_sample_queries.sql
├── Dockerfile · docker-compose.yml
└── Directory.Build.props · Directory.Packages.props · global.json
```

### Decisiones de diseño

- **Agregado `Student`.** Las inscripciones (`Enrollment`) solo se crean a través del estudiante, que valida el
  máximo de materias, el profesor repetido y las materias duplicadas. `ReplaceSubjects` valida la selección completa,
  así que se puede cambiar una materia por otra del mismo profesor en una sola operación.
- **La inscripción guarda el profesor.** `Enrollments.ProfessorId` permite un índice único `(StudentId, ProfessorId)`
  para la regla 7. Una FK compuesta hacia `Subjects (Id, ProfessorId)` impide que ese dato quede inconsistente.
- **Concurrencia optimista.** `Students.Version` es una propiedad sombra de EF Core, así que el dominio no la conoce.
  Se incrementa en cada cambio del estudiante o de sus materias. Si dos peticiones simultáneas intentan pasar de 3
  materias, una de ellas recibe `409 Conflict`.
- **CQRS ligero.** Los comandos pasan por el modelo de dominio (repositorios). Las consultas usan puertos de lectura
  (`IStudentReadRepository`, `ICatalogReadRepository`) que proyectan directamente a DTOs, sin seguimiento de cambios.
  Las consultas de compañeros solo leen de la base el nombre de los demás estudiantes.
- **Un caso de uso por puerto de entrada.** Son interfaces pequeñas y explícitas, sin librerías de mediación. Los
  controladores inyectan solo el caso de uso que necesita cada acción (`[FromServices]`).
- **Errores.** Siguen el formato Problem Details (RFC 9457): `400` validación, `404` no existe, `409` duplicado o
  concurrencia, `422` regla de negocio, con un `code` estable para el cliente.
- **Persistencia intercambiable.** El adaptador EF Core admite SQL Server, MySQL o SQLite. Se elige en la
  configuración, sin tocar el núcleo. En MySQL se comprobó que el esquema de EF Core y el de los scripts son idénticos.
- **Validación.** FluentValidation revisa la forma de la entrada en `Application`, con mensajes en español. El
  dominio protege sus invariantes por su cuenta.

---

## 3. Modelo de datos

```mermaid
erDiagram
    CreditPrograms ||--o{ Students : "se adhiere"
    Professors ||--|{ Subjects : "dicta (2)"
    Students ||--o{ Enrollments : "inscribe (máx. 3)"
    Subjects ||--o{ Enrollments : "tiene"

    CreditPrograms {
        int Id PK
        varchar Name UK
        varchar Description
    }
    Professors {
        int Id PK
        varchar FirstName
        varchar LastName
    }
    Subjects {
        int Id PK
        varchar Code UK
        varchar Name
        int Credits "CHECK (Credits = 3)"
        int ProfessorId FK
    }
    Students {
        int Id PK
        varchar FirstName
        varchar LastName
        varchar DocumentNumber UK
        varchar Email UK
        int CreditProgramId FK
        datetime CreatedAt
        datetime UpdatedAt
        int Version "concurrencia optimista"
    }
    Enrollments {
        int StudentId PK, FK
        int SubjectId PK, FK
        int ProfessorId FK "UNIQUE (StudentId, ProfessorId)"
        datetime EnrolledAt
    }
```

Datos de referencia: 1 programa de créditos, 5 profesores y 10 materias.

| Profesor | Materias |
|---|---|
| Carlos Ramírez | MAT101 Cálculo Diferencial · MAT102 Álgebra Lineal |
| Laura Gómez | PRG101 Fundamentos de Programación · PRG201 Estructuras de Datos |
| Andrés Torres | BDD101 Bases de Datos · ING201 Ingeniería de Software |
| María Fernández | FIS101 Física Mecánica · EST101 Probabilidad y Estadística |
| Jorge Herrera | RED101 Redes de Computadores · SOP101 Sistemas Operativos |

---

## 4. Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/programs` | Programas de créditos y sus reglas (3 créditos/materia, máx. 3 materias, 9 créditos) |
| `GET` | `/api/subjects` | Las 10 materias con su profesor |
| `GET` | `/api/professors` | Los 5 profesores con sus 2 materias |
| `POST` | `/api/students` | Registro en línea (opcionalmente con `subjectIds`) |
| `GET` | `/api/students?page=1&pageSize=20&search=` | Registros de todos los estudiantes (regla 8) |
| `GET` | `/api/students/{id}` | Detalle del estudiante |
| `PUT` | `/api/students/{id}` | Actualiza datos personales y programa |
| `DELETE` | `/api/students/{id}` | Elimina el registro y sus inscripciones |
| `GET` | `/api/students/{id}/classmates` | Nombres de los compañeros por clase (regla 9) |
| `PUT` | `/api/students/{id}/subjects` | Reemplaza la selección de materias |
| `POST` | `/api/students/{id}/subjects/{subjectId}` | Inscribe una materia |
| `DELETE` | `/api/students/{id}/subjects/{subjectId}` | Retira una materia |
| `GET` | `/health` | Estado de la API y de la base de datos |

Swagger UI: `/swagger` · Documento OpenAPI: `/openapi/v1.json` · Ejemplos listos para ejecutar:
[`src/Nexus.Api/Nexus.Api.http`](src/Nexus.Api/Nexus.Api.http).

**Ejemplo: registro**

```http
POST /api/students
Content-Type: application/json

{ "firstName": "Ana", "lastName": "Pérez", "documentNumber": "1012345678",
  "email": "ana.perez@example.com", "creditProgramId": 1, "subjectIds": [1, 3, 5] }
```

`201 Created` con el detalle: materias, profesores y `"totalCredits": 9`.

**Ejemplo: regla 7 incumplida** (`subjectIds: [1, 2]`, ambas de Carlos Ramírez):

```json
{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "La operación viola una regla de negocio.",
  "status": 422,
  "detail": "Las materias 'Cálculo Diferencial' y 'Álgebra Lineal' las dicta el mismo profesor; un estudiante no puede tener clases con el mismo profesor.",
  "code": "student.same_professor"
}
```

**Ejemplo: regla 9** (`GET /api/students/1/classmates`):

```json
{
  "studentId": 1,
  "studentName": "Ana Pérez",
  "classes": [
    { "subjectId": 1, "subjectCode": "MAT101", "subjectName": "Cálculo Diferencial",
      "professorName": "Carlos Ramírez", "classmates": ["Luis Gómez"] }
  ]
}
```

Códigos de negocio (`422`): `student.max_subjects_exceeded`, `student.same_professor`, `student.already_enrolled`,
`student.duplicate_subjects`.

---

## 5. Cómo ejecutar

**Requisito:** [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0).

### Opción A: inmediata, sin instalar base de datos (SQLite)

```bash
dotnet run --project src/Nexus.Api
```

En el entorno `Development` se usa SQLite (`nexus-dev.db`). El esquema y los datos de referencia se crean solos.
Abre <http://localhost:5080/swagger>.

### Opción B: SQL Server

1. Ejecuta los scripts en orden (con SSMS, Azure Data Studio o sqlcmd):
   ```bash
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i database/sqlserver/01_schema.sql
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i database/sqlserver/02_seed.sql
   ```
2. Ejecuta la API con el perfil `SqlServer` (ajusta `ConnectionStrings__Nexus` en
   `src/Nexus.Api/Properties/launchSettings.json` si no usas LocalDB):
   ```bash
   dotnet run --project src/Nexus.Api --launch-profile SqlServer
   ```

### Opción C: MySQL 8

1. Ejecuta los scripts (el 03 crea el usuario de aplicación `nexus_app`):
   ```bash
   mysql -u root -p < database/mysql/01_schema.sql
   mysql -u root -p < database/mysql/02_seed.sql
   mysql -u root -p < database/mysql/03_app_user.sql
   ```
2. Ejecuta la API con el perfil `MySql`:
   ```bash
   dotnet run --project src/Nexus.Api --launch-profile MySql
   ```

### Opción D: Docker Compose (API + MySQL)

```bash
docker compose up --build
```

MySQL se inicializa con los scripts de `database/mysql`. La API queda en <http://localhost:8080/swagger>.

### Configuración

| Clave | Valores | Descripción |
|---|---|---|
| `Persistence:Provider` | `SqlServer` · `MySql` · `Sqlite` | Motor del adaptador de persistencia |
| `Persistence:EnsureCreated` | `true` · `false` | Crea el esquema y los datos al iniciar si la base no existe (desarrollo y pruebas) |
| `ConnectionStrings:Nexus` | cadena de conexión | Conexión a la base de datos |
| `OpenApi:Enabled` | `true` · `false` | Publica `/openapi/v1.json` y `/swagger` |
| `Cors:AllowedOrigins` | lista de URLs | Orígenes permitidos para un frontend |

---

## 6. Pruebas

```bash
dotnet test
```

| Proyecto | Qué cubre |
|---|---|
| `Nexus.Domain.Tests` | Reglas 4, 5 y 7, invariantes del estudiante y del correo |
| `Nexus.Application.Tests` | Casos de uso con NSubstitute: validación, duplicados, 404, nada se guarda si se viola una regla |
| `Nexus.Api.IntegrationTests` | API completa por HTTP (`WebApplicationFactory` + SQLite en memoria): CRUD, reglas 1 a 9 y códigos HTTP |
| `Nexus.Architecture.Tests` | Dependencias entre capas, adaptadores internos y un caso de uso por puerto |

Las pruebas de integración usan SQLite en memoria por defecto. También se pueden ejecutar contra un motor real.
Cada clase de prueba crea una base temporal y la elimina al terminar:

```bash
NEXUS_TESTS_PROVIDER=MySql \
NEXUS_TESTS_CONNECTION="Server=localhost;Port=3306;Database={database};User=root;Password=<clave>" \
dotnet test --project tests/Nexus.Api.IntegrationTests
```

Para SQL Server: `NEXUS_TESTS_PROVIDER=SqlServer` y
`NEXUS_TESTS_CONNECTION="Server=(localdb)\MSSQLLocalDB;Database={database};Trusted_Connection=True;TrustServerCertificate=True"`.

---

## 7. Próximos pasos sugeridos

- **Autenticación** (JWT u OpenID Connect) para que cada estudiante gestione solo su propio registro y consulte sus
  compañeros sin indicar el `id` en la ruta.
- **Cliente web** (Angular o React) que consuma la API. CORS ya está configurable.
- **Migraciones de EF Core** si el esquema va a evolucionar (hoy los scripts SQL son la fuente oficial).
- Observabilidad con OpenTelemetry y versionado de la API.
