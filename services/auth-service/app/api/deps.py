import jwt
from fastapi import Depends
from fastapi.security import HTTPAuthorizationCredentials, HTTPBearer

from app.core.exceptions import AppError
from app.core.security import TokenPayload, decode_access_token
from app.models.user import Role

bearer_scheme = HTTPBearer(auto_error=False)


async def get_current_user(
    credentials: HTTPAuthorizationCredentials | None = Depends(bearer_scheme),
) -> TokenPayload:
    if credentials is None:
        raise AppError("Token no proporcionado", 401)

    try:
        return decode_access_token(credentials.credentials)
    except jwt.PyJWTError as exc:
        raise AppError("Token inválido o expirado", 401) from exc


def require_roles(*allowed_roles: Role):
    async def checker(user: TokenPayload = Depends(get_current_user)) -> TokenPayload:
        if user.role not in allowed_roles:
            raise AppError("No tienes permisos para realizar esta acción", 403)
        return user

    return checker
