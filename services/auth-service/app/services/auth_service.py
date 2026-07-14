import uuid

from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession

from app.core.exceptions import AppError
from app.core.security import create_access_token, hash_password, verify_password
from app.models.user import Role, User
from app.schemas.user import LoginRequest, RegisterRequest


async def register_user(db: AsyncSession, data: RegisterRequest, role: Role = Role.CLIENTE) -> tuple[User, str]:
    existing = await db.scalar(select(User).where(User.email == data.email))
    if existing:
        raise AppError("Ya existe un usuario con ese email", 409)

    user = User(
        email=data.email,
        hashed_password=hash_password(data.password),
        name=data.name,
        role=role,
    )
    db.add(user)
    await db.commit()
    await db.refresh(user)

    token = create_access_token(str(user.id), user.email, user.role)
    return user, token


async def login_user(db: AsyncSession, data: LoginRequest) -> tuple[User, str]:
    user = await db.scalar(select(User).where(User.email == data.email))
    if not user or not verify_password(data.password, user.hashed_password):
        raise AppError("Credenciales inválidas", 401)

    token = create_access_token(str(user.id), user.email, user.role)
    return user, token


async def get_user_by_id(db: AsyncSession, user_id: str) -> User:
    try:
        parsed_id = uuid.UUID(user_id)
    except ValueError as exc:
        raise AppError("Identificador de usuario inválido", 400) from exc

    user = await db.get(User, parsed_id)
    if not user:
        raise AppError("Usuario no encontrado", 404)
    return user
