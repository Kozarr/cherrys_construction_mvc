# Cherry's Construction Portal 🏗️

[![Status](https://img.shields.io/badge/Status-Completed-success.svg)]()
[![Architecture](https://img.shields.io/badge/Architecture-ASP.NET%20Core%20MVC-blue.svg)]()

> A full-stack ASP.NET Core MVC web application built for an Insulated Concrete Form (ICF) residential construction company to showcase services and manage business data.

## 📖 About the Project

Cherry's Construction Portal is a full-stack web application designed to streamline the digital presence and operational data for an ICF residential construction business. Built on **ASP.NET Core MVC** and **Entity Framework Core**, it separates application logic, user interface, and data models for maintainability and reliable data handling.

**Core Objectives:**
- Provide a clean, responsive interface for prospective clients to browse ICF construction services and past projects.
- Implement full CRUD functionality backed by a relational SQL Server database.
- Demonstrate clean MVC architecture, structured routing, and separation of concerns.

## ✨ Features

- **Dynamic Service Showcasing:** Browse construction services and project details through a responsive, custom-styled frontend.
- **Full CRUD Operations:** Create, read, update, and delete business records via Entity Framework Core and Microsoft SQL Server.
- **MVC Architecture:** Clean separation of concerns using C# Controllers, Razor Views (`.cshtml`), and Data Models.
- **Interactive UI:** Responsive layout styled with Bootstrap and SCSS, enhanced with JavaScript.

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core MVC, Entity Framework Core
- **Frontend:** HTML5, CSS3 / SCSS, Bootstrap, JavaScript, Razor Views (`.cshtml`)
- **Database:** Microsoft SQL Server

## 📂 Architecture Overview

- **Models (`/Models`):** C# classes representing the data schema and business logic, mapped to SQL Server via Entity Framework Core.
- **Views (`/Views`):** Razor templates (`.cshtml`) combined with HTML/CSS/JS to dynamically render the UI.
- **Controllers (`/Controllers`):** C# classes handling HTTP requests, database operations, and view routing.

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2022 (with the **ASP.NET and web development** workload) or the .NET SDK
- Microsoft SQL Server (or SQL Server Express / LocalDB)

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone [https://github.com/Kozarr/cherrys_construction_mvc.git](https://github.com/Kozarr/cherrys_construction_mvc.git)
   cd cherrys_construction_mvc
