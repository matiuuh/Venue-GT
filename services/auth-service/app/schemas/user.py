import uuid
from datetime import datetime

from pydantic import BaseModel, EmailStr, Field

from app.models.user import Role


class RegisterRequest(BaseModel):
    email: EmailStr
    password: str = Field(min_length=8)
    name: str = Field(min_length=2)


class LoginRequest(BaseModel):
    email: EmailStr
    password: str = Field(min_length=1)


class AdminCreateUserRequest(RegisterRequest):
    role: Role = Role.CLIENTE


class UserPublic(BaseModel):
    id: uuid.UUID
    email: EmailStr
    name: str
    role: Role
    created_at: datetime

    model_config = {"from_attributes": True}


class AuthResponse(BaseModel):
    user: UserPublic
    token: str
