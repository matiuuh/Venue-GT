from fastapi import APIRouter, Depends
from sqlalchemy.ext.asyncio import AsyncSession

from app.api.deps import get_current_user, require_roles
from app.core.security import TokenPayload
from app.db.session import get_db
from app.models.user import Role
from app.schemas.user import (
    AdminCreateUserRequest,
    AuthResponse,
    LoginRequest,
    RegisterRequest,
    UserPublic,
)
from app.services import auth_service

router = APIRouter(prefix="/api/auth", tags=["auth"])


@router.post("/register", response_model=AuthResponse, status_code=201)
async def register(data: RegisterRequest, db: AsyncSession = Depends(get_db)):
    user, token = await auth_service.register_user(db, data, Role.CLIENTE)
    return AuthResponse(user=UserPublic.model_validate(user), token=token)


@router.post("/login", response_model=AuthResponse)
async def login(data: LoginRequest, db: AsyncSession = Depends(get_db)):
    user, token = await auth_service.login_user(db, data)
    return AuthResponse(user=UserPublic.model_validate(user), token=token)


@router.get("/me", response_model=UserPublic)
async def me(
    current_user: TokenPayload = Depends(get_current_user),
    db: AsyncSession = Depends(get_db),
):
    user = await auth_service.get_user_by_id(db, current_user.sub)
    return UserPublic.model_validate(user)


@router.get("/verify")
async def verify(current_user: TokenPayload = Depends(get_current_user)):
    return {
        "valid": True,
        "user": {"sub": current_user.sub, "email": current_user.email, "role": current_user.role},
    }


@router.post(
    "/admin/users",
    response_model=AuthResponse,
    status_code=201,
    dependencies=[Depends(require_roles(Role.ADMIN))],
)
async def register_by_admin(data: AdminCreateUserRequest, db: AsyncSession = Depends(get_db)):
    user, token = await auth_service.register_user(db, data, data.role)
    return AuthResponse(user=UserPublic.model_validate(user), token=token)
