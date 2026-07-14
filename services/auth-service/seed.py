import asyncio

from sqlalchemy import select

from app.core.config import settings
from app.core.security import hash_password
from app.db.session import AsyncSessionLocal
from app.models.user import Role, User


async def main() -> None:
    if not settings.admin_email or not settings.admin_password:
        print("ADMIN_EMAIL / ADMIN_PASSWORD no configurados, se omite creación de admin.")
        return

    async with AsyncSessionLocal() as db:
        existing = await db.scalar(select(User).where(User.email == settings.admin_email))
        if existing:
            print(f"El admin {settings.admin_email} ya existe.")
            return

        admin = User(
            email=settings.admin_email,
            hashed_password=hash_password(settings.admin_password),
            name=settings.admin_name,
            role=Role.ADMIN,
        )
        db.add(admin)
        await db.commit()
        print(f"Admin creado: {settings.admin_email}")


if __name__ == "__main__":
    asyncio.run(main())
