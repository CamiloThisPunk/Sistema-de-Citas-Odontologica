# 📋 Reporte de Funcionalidad — Sistema Clínica Dental

**Proyecto:** DentalClinic  
**Fecha de generación:** 18 de mayo de 2026  
**URL local:** http://localhost:5272  
**Framework:** ASP.NET Core MVC (.NET 10)

---

## 1. Arquitectura del Proyecto

El sistema sigue el patrón de **Clean Architecture** con 4 capas:

```mermaid
graph TB
    subgraph "DentalClinic.Web"
        A[Controllers] --> B[Views / Razor]
        A --> C[DTOs]
        A --> D[AutoMapper Profiles]
    end
    subgraph "DentalClinic.Infrastructure"
        E[Data / EF Core DbContext]
        F[Repositories / UnitOfWork]
        G[Services - EmailService]
        H[Seeders / DataSeeder]
        I[Migrations]
    end
    subgraph "DentalClinic.Domain"
        J[Entities]
        K[Enums]
        L[Interfaces]
    end
    subgraph "DentalClinic.Tests"
        M[CitasValidationTests]
        N[FacturacionTests]
        O[UnitOfWorkTests]
    end
    A --> F
    A --> G
    F --> E
    F --> J
    G --> L
    E --> J
```

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| **Presentación** | `DentalClinic.Web` | Controllers MVC, Vistas Razor, DTOs, AutoMapper |
| **Infraestructura** | `DentalClinic.Infrastructure` | EF Core (SQLite), Repositorios, Unit of Work, Email Service, Seeders |
| **Dominio** | `DentalClinic.Domain` | Entidades, Enumeraciones, Interfaces/Contratos |
| **Pruebas** | `DentalClinic.Tests` | Pruebas unitarias con MSTest |

### Stack Tecnológico

| Tecnología | Versión / Detalle |
|------------|-------------------|
| .NET | 10.0 (Preview) |
| Base de datos | SQLite (`DentalClinic.db`) |
| ORM | Entity Framework Core 10.0 |
| Autenticación | ASP.NET Core Identity |
| Mapping | AutoMapper 12.0.1 |
| Paginación | X.PagedList.Mvc.Core 10.5.9 |
| Email | MailKit 4.12.0 / MimeKit |
| Estilos | TailwindCSS (compilado via npm) |

---

## 2. Usuarios y Contraseñas de Prueba

### 👤 Usuario Administrador (creado automáticamente al iniciar)

| Campo | Valor |
|-------|-------|
| **Correo electrónico** | `admin@clinicadental.com` |
| **Contraseña** | `Admin123!` |
| **Rol** | Admin |

> [!IMPORTANT]
> Este usuario se crea automáticamente durante el `DataSeeder` en el arranque de la aplicación si no existe previamente. Se le asigna el rol **"Admin"**.

### 🔐 Política de Contraseñas (Desarrollo)

Las reglas de contraseña están relajadas para facilitar las pruebas:

| Regla | Valor |
|-------|-------|
| Longitud mínima | 6 caracteres |
| Requiere dígito | ❌ No |
| Requiere mayúscula | ❌ No |
| Requiere minúscula | ❌ No |
| Requiere carácter especial | ❌ No |
| Email único requerido | ✅ Sí |
| Confirmación de cuenta | ❌ No |

> [!TIP]
> Cualquier usuario puede registrarse desde la pantalla de **Registro** (`/Account/Register`) con un email único y una contraseña de al menos 6 caracteres.

---

## 3. Módulos Funcionales

### 3.1 🔐 Módulo de Autenticación (`AccountController`)

| Funcionalidad | Ruta | Método | Descripción |
|---------------|------|--------|-------------|
| Iniciar sesión | `/Account/Login` | GET/POST | Formulario de login con email y contraseña |
| Registro | `/Account/Register` | GET/POST | Crear nueva cuenta de usuario |
| Cerrar sesión | `/Account/Logout` | POST | Cierra la sesión activa |
| Acceso denegado | `/Account/AccessDenied` | GET | Página mostrada cuando se carece de permisos |

**Características:**
- Cookie de autenticación persistente por 7 días con `SlidingExpiration`
- Redirección automática al Home si el usuario ya está autenticado
- Cookie HTTP-Only llamada `DentalClinic.Auth`

---

### 3.2 👥 Módulo de Pacientes (`PacientesController`)

| Funcionalidad | Ruta | Método | Descripción |
|---------------|------|--------|-------------|
| Listado | `/Pacientes` | GET | Lista paginada (8 por página) con búsqueda y ordenamiento |
| Crear | `/Pacientes/Create` | GET/POST | Formulario para registrar nuevo paciente |
| Editar | `/Pacientes/Edit/{id}` | GET/POST | Modificar datos de un paciente existente |
| Eliminar | `/Pacientes/Delete/{id}` | GET/POST | Confirmación y eliminación de paciente |

**Campos del paciente:**
- Nombre (obligatorio, 2-100 caracteres)
- Apellido (obligatorio, 2-100 caracteres)
- Fecha de nacimiento (obligatoria)
- Teléfono (opcional, máx. 20 caracteres)
- Email (opcional, validación de formato)
- Dirección (opcional, máx. 250 caracteres)
- Estado Activo/Inactivo
- Fecha de registro (automática)

**Filtros disponibles:**
- Búsqueda por nombre, apellido, email o teléfono
- Ordenamiento por nombre (asc/desc) o fecha de registro (asc/desc)

---

### 3.3 📅 Módulo de Citas (`CitasController`)

| Funcionalidad | Ruta | Método | Descripción |
|---------------|------|--------|-------------|
| Listado | `/Citas` | GET | Lista paginada (10 por página) con filtros |
| Crear | `/Citas/Create` | GET/POST | Agendar nueva cita |
| Editar | `/Citas/Edit/{id}` | GET/POST | Modificar cita existente |
| Confirmar | `/Citas/Confirmar/{id}` | POST | Cambiar estado a Confirmada |
| Cancelar | `/Citas/Cancelar/{id}` | GET/POST | Cancelar cita con motivo |
| Verificar disponibilidad | `/Citas/VerificarDisponibilidad` | GET (API) | Endpoint JSON para validar horarios |

**Estados de una cita (`EstadoCita`):**

```
Programada → Confirmada → EnProceso → Completada
                ↓                        
            Cancelada    NoAsistio
```

| Estado | Descripción |
|--------|-------------|
| `Programada` | Cita recién creada, pendiente de confirmación |
| `Confirmada` | Cita confirmada por el personal |
| `EnProceso` | Cita en ejecución |
| `Completada` | Cita finalizada exitosamente |
| `Cancelada` | Cita cancelada (se registra motivo) |
| `NoAsistio` | Paciente no se presentó |

**Validaciones de negocio:**
- ✅ Detección de **conflictos de horario**: no se permite solapar citas del mismo paciente
- ✅ Solo citas en estado `Programada` pueden confirmarse
- ✅ Envío automático de **notificación por email** al crear y confirmar citas
- ✅ Envío de email de cancelación con motivo

---

### 3.4 💰 Módulo de Facturación (`FacturacionController`)

| Funcionalidad | Ruta | Método | Descripción |
|---------------|------|--------|-------------|
| Listado | `/Facturacion` | GET | Lista paginada con búsqueda, filtros y ordenamiento |
| Detalle | `/Facturacion/Detail/{id}` | GET | Vista completa de factura con citas y pagos |
| Crear | `/Facturacion/Create` | GET/POST | Generar nueva factura vinculando citas completadas |
| Registrar pago | `/Facturacion/RegistrarPago` | GET/POST | Registrar un pago contra una factura |
| Calcular total | `/Facturacion/CalcularTotal` | GET (API) | Endpoint JSON para calcular totales desde JS |

**Estados de factura (`EstadoFactura`):**

| Estado | Descripción |
|--------|-------------|
| `Pendiente` | Factura creada, sin pagos |
| `ParcialmentePagada` | Tiene pagos pero no cubre el total |
| `Pagada` | Totalmente pagada |
| `Anulada` | Factura anulada |

**Métodos de pago (`MetodoPago`):**

| Método |
|--------|
| Efectivo |
| Tarjeta de Crédito |
| Tarjeta de Débito |
| Transferencia |
| Otro |

**Flujo de facturación:**
1. Seleccionar paciente
2. Seleccionar citas **completadas** y sin facturar del paciente
3. Definir porcentaje de impuesto
4. El sistema calcula: `Subtotal` → `Impuesto` → `Total`
5. Se genera número automático: `F-{yyyyMMdd}-{###}`
6. Se envía email de factura al paciente

**Flujo de pago:**
1. Desde el detalle de factura, se accede a "Registrar Pago"
2. Se muestra el saldo pendiente
3. Se registra monto (no puede exceder el saldo), método, referencia y observaciones
4. El sistema actualiza el estado de la factura automáticamente
5. Se envía recibo de pago por email

---

### 3.5 📧 Módulo de Notificaciones (`EmailService`)

El sistema envía emails automáticos en los siguientes eventos:

| Evento | Método | Cuándo |
|--------|--------|--------|
| Confirmación de cita | `SendAppointmentConfirmationAsync` | Al crear o confirmar una cita |
| Recordatorio de cita | `SendAppointmentReminderAsync` | N horas antes de la cita |
| Cancelación de cita | `SendAppointmentCancellationAsync` | Al cancelar una cita |
| Factura generada | `SendInvoiceAsync` | Al crear una nueva factura |
| Recibo de pago | `SendPaymentReceiptAsync` | Al registrar un pago |

> [!NOTE]
> Si el envío de email falla, el sistema registra una advertencia en el log pero **no interrumpe** la operación principal. Los emails requieren configuración SMTP en `appsettings.json`.

---

### 3.6 🏠 Página de Inicio (`HomeController`)

- **Usuarios no autenticados**: Landing page pública con llamada a la acción para iniciar sesión o registrarse
- **Usuarios autenticados**: Dashboard con:
  - Accesos directos a "Nuevo Paciente" y "Agendar Cita"
  - Banner de acceso rápido a Facturación
  - Componente de calendario de citas (`CalendarioCitas` ViewComponent)

---

## 4. Datos Semilla (DataSeeder)

El sistema carga datos de prueba automáticamente en el primer inicio si la base de datos está vacía.

### 4.1 Servicios Dentales (12 registros)

| Servicio | Precio | Duración |
|----------|--------|----------|
| Limpieza Dental | $500.00 | 45 min |
| Extracción Simple | $800.00 | 30 min |
| Extracción de Muela | $1,500.00 | 60 min |
| Blanqueamiento Dental | $2,500.00 | 90 min |
| Empaste (Resina) | $700.00 | 40 min |
| Radiografía Periapical | $250.00 | 15 min |
| Ortodoncia – Consulta | $400.00 | 30 min |
| Carilla de Porcelana | $4,500.00 | 120 min |
| Endodoncia (Conducto) | $3,200.00 | 90 min |
| Revisión General | $350.00 | 20 min |
| Prótesis Parcial | $6,000.00 | 60 min |
| Corona de Porcelana | $5,500.00 | 90 min |

### 4.2 Pacientes de Prueba (8 registros)

| # | Nombre | Apellido | Nacimiento | Teléfono | Email | Estado |
|---|--------|----------|------------|----------|-------|--------|
| 1 | Ana | Martínez | 15/04/1990 | 9999-1001 | ana.martinez@ejemplo.com | ✅ Activo |
| 2 | Carlos | Rodríguez | 22/08/1985 | 9999-1002 | carlos.rodriguez@ejemplo.com | ✅ Activo |
| 3 | María | López | 05/12/1978 | 9999-1003 | maria.lopez@ejemplo.com | ✅ Activo |
| 4 | Roberto | Hernández | 18/03/1995 | 9999-1004 | roberto.hernandez@ejemplo.com | ✅ Activo |
| 5 | Sofía | García | 30/07/2000 | 9999-1005 | sofia.garcia@ejemplo.com | ✅ Activo |
| 6 | Jorge | Mejía | 14/11/1970 | 9999-1006 | *(sin email)* | ✅ Activo |
| 7 | Lucía | Ramos | 09/02/1988 | 9999-1007 | lucia.ramos@ejemplo.com | ❌ Inactivo |
| 8 | Diego | Flores | 25/09/1993 | 9999-1008 | diego.flores@ejemplo.com | ✅ Activo |

### 4.3 Citas de Prueba (10 registros)

| Paciente | Servicio | Estado | Periodo |
|----------|----------|--------|---------|
| Ana Martínez | Limpieza Dental | Completada | Pasada (-15 días) |
| Carlos Rodríguez | Revisión General | Completada | Pasada (-10 días) |
| María López | Extracción Simple | Completada | Pasada (-7 días) |
| Ana Martínez | Empaste (Resina) | No Asistió | Pasada (-5 días) |
| Roberto Hernández | Blanqueamiento | Cancelada | Pasada (-3 días) |
| Carlos Rodríguez | Limpieza Dental | Confirmada | Hoy |
| María López | Revisión General | Programada | Mañana |
| Roberto Hernández | Empaste (Resina) | Programada | +2 días |
| Sofía García | Blanqueamiento | Programada | +3 días |
| Ana Martínez | Limpieza Dental | Programada | +7 días |

### 4.4 Factura de Prueba (1 registro)

| Campo | Valor |
|-------|-------|
| Número | F-SEED-001 |
| Paciente | Ana Martínez |
| Impuesto | 15% |
| Estado | Parcialmente Pagada |
| Pago registrado | Subtotal pagado en efectivo (impuesto pendiente) |

---

## 5. Pruebas Unitarias

El proyecto `DentalClinic.Tests` contiene las siguientes clases de prueba:

| Archivo | Descripción |
|---------|-------------|
| `CitasValidationTests.cs` | Validación de lógica de citas (conflictos de horario, cambios de estado) |
| `FacturacionTests.cs` | Validación de facturación (cálculos, pagos, estados) |
| `UnitOfWorkTests.cs` | Pruebas del patrón Unit of Work y repositorios genéricos |

**Framework:** MSTest  
**Ejecutar pruebas:**
```bash
dotnet test
```

---

## 6. Cómo Ejecutar

```bash
# 1. Navegar al proyecto web
cd DentalClinic.Web

# 2. Ejecutar la aplicación
dotnet run

# 3. Abrir en el navegador
# http://localhost:5272
```

> [!TIP]
> La base de datos SQLite se crea automáticamente con las migraciones y datos semilla en el primer inicio. No se requiere configuración adicional para desarrollo.

---

## 7. Resumen de Endpoints

| Módulo | Ruta base | Requiere auth |
|--------|-----------|---------------|
| Home | `/` | ❌ (landing) / ✅ (dashboard) |
| Account | `/Account/*` | ❌ |
| Pacientes | `/Pacientes/*` | ✅ |
| Citas | `/Citas/*` | ✅ |
| Facturación | `/Facturacion/*` | ✅ |
