# MiDespensa
# 📦 MiDespensa - Proyecto Backend 2

Sistema Full-Stack para la gestión inteligente de una despensa de alimentos.

## 🛠️ Tecnologías Utilizadas
*   **Backend:** C# (.NET 8), ASP.NET Core Web API, Entity Framework Core
*   **Base de Datos:** SQL Server (Docker)
*   **Seguridad:** Autenticación JWT (JSON Web Tokens)
*   **Frontend:** HTML5, CSS3, JavaScript (Vanilla), Bootstrap 5, Chart.js
*   **Herramientas:** Swagger, Docker, Git

## 🚀 Características Principales
*   Registro y Login de usuarios con tokens JWT.
*   Gestión de múltiples "Hogares" (Workspaces) y roles (Admin/Miembro).
*   Control de inventario con alertas de stock bajo y fechas de caducidad.
*   Generación automática de listas de compras.
*   Dashboard con gráfico estadístico en tiempo real.
*   Exportación de inventario a PDF.

## ⚙️ Cómo ejecutar el proyecto localmente
1. Clonar el repositorio.
2. Levantar la base de datos en Docker: `docker start sql_midespensa`
3. Ejecutar el script SQL adjunto en SSMS.
4. Correr el backend: `cd MiDespensa && dotnet run`
5. Abrir el frontend: `index.html` en el navegador.

**Desarrollado por:** [Tu Nombre]
