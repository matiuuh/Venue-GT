FROM python:3.13-slim

WORKDIR /app

# copia solo el archivo requirements.txt para instalar dependencias
COPY requirements.txt .

# Instala las dependencias del proyecto
# no cache-dir evita que pip almacene en caché los paquetes descargados, lo que reduce el tamaño de la imagen final
RUN pip install --no-cache-dir -r requirements.txt

# Copia el resto del código fuente a la carpeta /app
COPY . .

# Expone el puerto en el que la aplicación se ejecutará
EXPOSE 4001

# Comando para ejecutar la aplicación FastAPI usando Uvicorn
CMD ["uvicorn", "app.main:app", "--host", "0.0.0.0", "--port", "4001"]
