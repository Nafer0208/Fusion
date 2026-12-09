# MypeChat - Chatbot de Gestión de Compras

Proyecto de chatbot para gestión de compras en línea (CasaTIC / MypeChat).

---

## ¿Qué incluye este proyecto?

| Parte | Tecnología | Carpeta |
|-------|------------|---------|
| API (Servidor) | C# / .NET 10 + PostgreSQL | `backend/MypeChat.Api/` |
| Panel Admin | React + Vite + Tailwind | `frontend/` |
| Base de datos | PostgreSQL 16 (Docker) | `compose.yaml` |

---

## Cómo arrancar el proyecto (paso a paso)

### 1. Levantar la base de datos

Abre una terminal en la carpeta raíz del proyecto (`mypechat-bot`) y ejecuta:

```bash
docker compose up -d
```

Esto inicia PostgreSQL en el puerto 5432.

---

### 2. Configurar y correr el Backend (API)

```bash
cd backend/MypeChat.Api

# Restaurar paquetes
dotnet restore

# Crear las tablas en la base de datos (solo la primera vez)
dotnet ef migrations add Inicial
dotnet ef database update

# Correr la API
dotnet run
```

La API quedará en: **http://localhost:5029**

---

### 3. Correr el Frontend

Abre **otra terminal**:

```bash
cd frontend

# Instalar dependencias (solo la primera vez)
npm install

# Correr
npm run dev
```

El panel quedará en: **http://localhost:5173**

---

## Cómo registrarte e iniciar sesión

1. Abre http://localhost:5173
2. Haz clic en **"Regístrate"**
3. Escribe nombre, email y contraseña
4. ¡Listo! Entrarás al panel

También puedes registrarte desde PowerShell:

```powershell
$body = @{
    nombre = "Luis Garcia"
    email = "luis@test.com"
    password = "123456"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5029/api/auth/register" -Method POST -ContentType "application/json" -Body $body
```

---

## Endpoints principales de la API

| Método | URL | Descripción | ¿Requiere token? |
|--------|-----|-------------|------------------|
| POST | `/api/auth/register` | Crear cuenta | No |
| POST | `/api/auth/login` | Iniciar sesión | No |
| GET | `/api/productos` | Listar productos | Sí |
| POST | `/api/productos` | Crear producto | Sí |
| GET | `/api/clientes` | Listar clientes | Sí |
| GET | `/api/pedidos` | Listar pedidos | Sí |

---

## Estructura del proyecto

```
mypechat-bot/
├── backend/
│   └── MypeChat.Api/
│       ├── Controllers/     ← Endpoints (Auth, Productos, Clientes, Pedidos)
│       ├── Models/          ← Producto, Cliente, Pedido, Usuario
│       ├── DTOs/            ← Datos de login/registro
│       ├── Data/            ← Conexión a la base de datos
│       └── Program.cs       ← Configuración del servidor
├── frontend/
│   └── src/
│       ├── pages/Login.jsx  ← Pantalla de login/registro
│       ├── services/api.js  ← Comunicación con la API
│       └── App.jsx          ← Panel principal
└── compose.yaml             ← Docker (PostgreSQL)
```

---

## Problemas comunes

**"Failed to determine the https port"**  
→ Ya está solucionado (se desactivó la redirección HTTPS en desarrollo).

**No conecta a la base de datos**  
→ Verifica que Docker esté corriendo: `docker compose up -d`

**El frontend no carga productos**  
→ Asegúrate de que la API esté corriendo en el puerto 5029 y que hayas iniciado sesión.

---

## Próximos pasos del proyecto (según la guía)

1. ✅ Infraestructura + Base de datos
2. ✅ Modelos y DbContext
3. ✅ Autenticación JWT
4. ✅ CRUD de Productos, Clientes y Pedidos
5. ⬜ Integración de Webhooks (WhatsApp / Messenger)
6. ⬜ Motor de intenciones del chatbot
7. ⬜ Carrito y enlaces de pago
8. ⬜ Mejorar el panel de administración
