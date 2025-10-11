# 💬 Live Chat System APIs

This repository contains the **backend** of a real-time live chat system built with **.NET 8** and **SignalR**.  
It provides RESTful APIs and real-time communication endpoints to support a chat frontend (built separately in Angular).

---

## 🧱 Project Structure

```
Live-Chat-System-APIs/
┣ 📂 LiveChatSystem.API               # Presentation layer (controllers, SignalR hubs, configurations)
┣ 📂 LiveChatSystem.Application       # Application logic and service interfaces
┣ 📂 LiveChatSystem.Domain            # Core entities and domain models
┣ 📂 LiveChatSystem.Infrastructure    # Data access, EF Core context, and repository implementations
┣ 📜 LiveChatSystem.sln               # Solution file
┗ 📜 README.md                        # This file
```

---

## ⚙️ Technologies Used

- **.NET 8**
- **ASP.NET Core Web API**
- **SignalR** for real-time communication
- **Entity Framework Core** for ORM and database access
- **SQL Server** (default database)
- **Swagger / Swashbuckle** for API documentation
- **Dependency Injection**
- **Repository Pattern**

---

## 🚀 Getting Started

Follow these steps to run the backend locally.

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/sara-yasserr/Live-Chat-System-APIs.git
cd Live-Chat-System-APIs
```

### 2️⃣ Restore Dependencies
```bash
dotnet restore
```

### 3️⃣ Apply Migrations (if needed)
Ensure you have a valid connection string in:

`LiveChatSystem.API/appsettings.json`

Then run:
```bash
dotnet ef database update --project LiveChatSystem.Infrastructure/LiveChatSystem.Infrastructure.csproj --startup-project LiveChatSystem.API/LiveChatSystem.API.csproj
```

### 4️⃣ Run the Application
```bash
dotnet run --project LiveChatSystem.API/LiveChatSystem.API.csproj
```

By default, the API will run at:
```
https://localhost:5220
```

---

## 📘 Swagger API Documentation

Swagger is enabled for easy testing and API exploration.

Once the project is running, open your browser and go to:

👉 https://localhost:5220/swagger/index.html

There you can:

- Browse all available endpoints  
- Test requests directly from the browser  
- View request/response schemas  

---

## 💬 SignalR Hub

The main SignalR hub is located in:

`LiveChatSystem.API/Hubs/ChatHub.cs`

**Example Hub Endpoint:**
```
/chathub
```

**Clients can connect using:**
```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:5220/chathub")
    .build();
```

---

## 🧩 Layers Overview

| Layer | Description |
|-------|--------------|
| **API** | Contains controllers, SignalR hubs, and configurations. Entry point of the application. |
| **Application** | Handles business logic and defines service interfaces. |
| **Domain** | Contains entities and core models. |
| **Infrastructure** | Implements data persistence and external integrations. |

---

## 🧠 Development Notes

- The frontend (Angular app) is located in a separate repository.  
- Make sure **SQL Server** is running before applying migrations.  
- Modify connection strings in `appsettings.json` if needed.  
- Swagger is available only in **Development mode** by default.  
- Logs and configurations can be extended in `Program.cs`.  

---

## 📜 License

This project is open-source and available under the **MIT License**.

---

## 👩‍💻 Author

**Sara Yasser**
