# auth-service

Servicio de autenticación y autorización para Venue-GT. Maneja registro/login de usuarios (clientes y admins) y emite JWT que los demás servicios (venues, reservations, etc.) usan para validar peticiones.

## Stack

- Python + FastAPI
- PostgreSQL + SQLAlchemy 2.0 (async, driver `asyncpg`) + Alembic
- JWT (HS256, PyJWT) + bcrypt
- Validación con Pydantic v2

## Requisitos previos

- Python 3.11+
- Una instancia de PostgreSQL corriendo localmente

## Puesta en marcha local

```bash
cd services/auth-service
python -m venv .venv
source .venv/Scripts/activate      # en Windows con Git Bash; en PowerShell: .venv\Scripts\Activate.ps1
pip install -r requirements.txt

cp .env.example .env                # ajusta DATABASE_URL, JWT_SECRET, etc.

alembic revision --autogenerate -m "create users table"
alembic upgrade head

python seed.py                      # crea el admin inicial (según ADMIN_EMAIL/ADMIN_PASSWORD del .env)

uvicorn app.main:app --reload --port 4001
```

Documentación interactiva (Swagger) disponible en `http://localhost:4001/docs` una vez levantado.

## Endpoints

| Método | Ruta                    | Auth requerida         | Descripción                                        |
|--------|-------------------------|------------------------|-----------------------------------------------------|
| GET    | `/health`               | No                     | Health check                                        |
| POST   | `/api/auth/register`    | No                     | Registro público, siempre crea rol `CLIENTE`        |
| POST   | `/api/auth/login`       | No                     | Login, retorna `{ user, token }`                    |
| GET    | `/api/auth/me`          | Sí (Bearer)            | Retorna el usuario autenticado                      |
| GET    | `/api/auth/verify`      | Sí (Bearer)            | Verifica el token y retorna el payload decodificado |
| POST   | `/api/auth/admin/users` | Sí (Bearer, rol ADMIN) | Crea un usuario con rol arbitrario (CLIENTE/ADMIN)  |

## Cómo otros servicios validan el JWT

Todos los servicios comparten el mismo `JWT_SECRET`. Cualquier servicio puede verificar el token localmente sin llamar a auth-service, por ejemplo en Go:

```go
token, err := jwt.Parse(tokenString, func(t *jwt.Token) (interface{}, error) {
    return []byte(os.Getenv("JWT_SECRET")), nil
})
```

## Notas de diseño

- Las contraseñas se guardan con `bcrypt`, nunca en texto plano.
- El registro público (`/register`) siempre asigna rol `CLIENTE`; los admins solo se crean vía seed inicial o por otro admin autenticado (`/admin/users`).
- El JWT incluye `sub` (id de usuario), `email` y `role`.
