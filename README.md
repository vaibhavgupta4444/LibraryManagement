# 📚 Library Management System

A comprehensive web-based library management system built with ASP.NET Core 8.0 and MySQL, designed to manage books, students, and book lending operations efficiently.

## 🎬 Demo Video

Watch the Library Management System in action:

[![Library Management System Demo](https://img.shields.io/badge/▶️%20Watch%20Demo-Video-red?style=for-the-badge&logo=youtube)](https://drive.google.com/file/d/16YTJXRwFa8m_FlHoCZcwSKlchWQJnc8U/view?usp=sharing)

> **📹 Demo Highlights:**
> - Admin dashboard and book management
> - Student search and book borrowing process  
> - Real-time status tracking and notifications
> - Responsive design across different devices
> - Complete workflow from login to book return

## ✨ Features

### 👑 Admin Features
- **Dashboard**: Overview of total books, students, and active issues
- **Book Management**: Add, edit, delete, and search books
- **Student Management**: Manage student accounts and view their history
- **Issue Management**: Track book lending and returns with pagination
- **User Authentication**: Secure login/logout with role-based access

### 🎓 Student Features
- **My Books**: Paginated view of current and past book issues
- **Book Browsing**: Search and filter available books
- **Issue History**: Track borrowing history with status indicators
- **Profile Management**: View and update personal information

### 🔧 Technical Features
- **Pagination**: Efficient data loading with customizable page sizes
- **Search & Filtering**: Advanced filtering options across all modules
- **Responsive Design**: Bootstrap 5 for mobile-friendly interface
- **AJAX Operations**: Smooth user interactions with jQuery
- **Status Tracking**: Real-time status for overdue, due soon, and active books
- **Audit Trail**: Track creation and modification timestamps

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Database**: MySQL with Entity Framework Core
- **ORM**: Pomelo.EntityFrameworkCore.MySql
- **Authentication**: JWT Bearer Tokens + Session Management
- **Password Security**: BCrypt.Net for password hashing

### Frontend
- **UI Framework**: Bootstrap 5.3
- **Icons**: Bootstrap Icons
- **JavaScript**: jQuery 3.6
- **Styling**: Custom CSS with responsive design

### Architecture
- **Pattern**: Clean Architecture with Service Layer
- **Dependency Injection**: Built-in ASP.NET Core DI Container
- **Data Access**: Repository pattern with Entity Framework Core
- **Models**: Domain-driven design with proper entity relationships

## 📁 Project Structure

```
LibraryManagement/
├── Application/
│   ├── Interfaces/          # Service interfaces
│   └── Services/           # Business logic implementation
├── Controllers/
│   ├── Admin/              # Admin-specific controllers
│   ├── Student/            # Student-specific controllers
│   └── AuthController.cs   # Authentication controller
├── Domain/
│   └── Enums/             # Domain enumerations (Role, etc.)
├── Infrastructure/
│   └── Data/              # Database context and configuration
├── Migrations/            # EF Core database migrations
├── Models/               # Entity models (User, Book, Issue)
├── ViewModels/           # DTOs and pagination models
├── Views/                # Razor views
│   ├── Admin/            # Admin interface views
│   ├── Student/          # Student interface views
│   └── Shared/           # Shared layouts and partials
├── Extensions/           # Helper extensions
├── Middleware/           # Custom middleware (JWT, etc.)
└── wwwroot/             # Static files (CSS, JS, images)
```

## 🚀 Getting Started

### Prerequisites
- **.NET 8.0 SDK** or later
- **MySQL Server** 8.0 or later
- **Visual Studio 2022** or **JetBrains Rider** (recommended)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd LibraryManagement
   ```

2. **Configure Database Connection**
   Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=LibraryManagement;User=root;Password=your_password;"
     }
   }
   ```

3. **Install Dependencies**
   ```bash
   dotnet restore
   ```

4. **Run Database Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access the Application**
   - Open your browser and navigate to `https://localhost:5001`
   - Default admin credentials will be created during first run

## 📊 Database Schema

### Core Entities
- **Users**: Student and admin user management
- **Books**: Book catalog with availability tracking
- **Issues**: Book lending transactions with due dates
- **Base**: Audit fields (CreatedAt, UpdatedAt, etc.)

### Relationships
- Users (1) → Issues (Many)
- Books (1) → Issues (Many)
- Issues → Users & Books (Many-to-One)

## 🔐 Authentication & Security

- **Role-based Authorization**: Admin and Student roles
- **Password Security**: BCrypt hashing with salt
- **Session Management**: Secure session handling
- **CSRF Protection**: Anti-forgery tokens
- **SQL Injection Prevention**: EF Core parameterized queries

## 📱 User Interface

### Responsive Design
- **Mobile-first**: Optimized for all screen sizes
- **Modern UI**: Clean Bootstrap 5 interface
- **Intuitive Navigation**: Role-based navigation menus
- **Status Indicators**: Visual status badges and alerts

### User Experience
- **Pagination**: Handles large datasets efficiently
- **Real-time Feedback**: Loading indicators and success/error messages
- **Search Functionality**: Quick and advanced search options
- **Filter Options**: Multiple filtering criteria

## 📈 Performance Features

- **Database Optimization**: Efficient queries with proper indexing
- **Pagination**: Server-side pagination to handle large datasets
- **Lazy Loading**: Optimized data loading strategies
- **Caching**: Session-based caching for user data

## 🧪 Development

### Running in Development
```bash
dotnet watch run
```

### Database Migrations
```bash
# Add new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## 📝 API Endpoints

### Authentication
- `POST /Auth/Login` - User login
- `POST /Auth/Logout` - User logout

### Admin Endpoints
- `GET /Admin/Dashboard` - Admin dashboard
- `GET /Admin/Books` - Manage books
- `GET /Admin/Students` - Manage students  
- `GET /Admin/Issues` - Manage issues

### Student Endpoints
- `GET /Student/MyBooks` - View borrowed books
- `GET /Student/Books` - Browse available books
- `GET /Student/Dashboard` - Student dashboard

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Library Management System**
- Built with ❤️ using ASP.NET Core 8.0
- Database: MySQL with Entity Framework Core
- UI: Bootstrap 5 with jQuery

## 📞 Support

For support, email your-email@example.com or create an issue in this repository.

---

## 🔄 Version History

### v1.0.0 (Current)
- ✅ User authentication and authorization
- ✅ Book management (CRUD operations)
- ✅ Student management
- ✅ Issue tracking with pagination
- ✅ Responsive UI with Bootstrap 5
- ✅ Search and filtering capabilities
- ✅ Status tracking and notifications

### Upcoming Features
- 📧 Email notifications for due dates
- 📱 Mobile app support
- 📊 Advanced reporting and analytics
- 🔔 Push notifications
- 📖 Book recommendations
- 💾 Data export functionality

---

**🚀 Ready to manage your library efficiently!** 📚