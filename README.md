# Gym Management System

A complete C# .NET 6 WPF desktop application for gym management featuring MVVM architecture, Entity Framework Core with SQLite, and modern Material Design UI.

## Features

### Member Management
- Add/edit/delete members with full information (name, age, gender, phone, email)
- Assign membership plans with automatic end date calculation
- Track payment status (Paid, Pending, Expired)
- Search bar with advanced filters (status, plan, gender)
- View remaining days until membership expiration

### Membership Plans
- Create and manage membership packages (monthly, quarterly, yearly, VIP, student)
- Set duration (days) and pricing
- Auto-suggest expiration dates when assigning to members

### Payments
- Record new payments with amount, date, and payment method
- View payment history per member
- Track unpaid/expired memberships
- Auto-update membership end date when renewing

### Attendance Tracking
- Quick check-in by member ID or phone number
- Check-in from member dropdown
- View today's attendance
- Filter by date range (Today, Last 7 Days, Last 30 Days, Custom)

### Dashboard
- Real-time statistics: Active members, Today's check-ins, Monthly revenue, Expiring memberships
- Interactive charts: Daily check-ins (7 days), Monthly revenue (6 months)
- Quick view of expiring memberships and recent check-ins

### Admin System
- Secure login with BCrypt password hashing
- Role-based access control (Admin / Staff)
- Admin-only access to user management
- Create/edit/delete admin accounts

## Technology Stack

- **.NET 6.0** - Target framework
- **WPF** - Windows Presentation Foundation for desktop UI
- **MVVM Pattern** - Clean separation of concerns
- **Entity Framework Core 7** - ORM with SQLite database
- **MaterialDesignInXAML** - Modern Material Design UI components
- **LiveCharts2** - Interactive charts for dashboard
- **BCrypt.Net** - Secure password hashing
- **Microsoft.Extensions.DependencyInjection** - IoC container

## Project Structure

```
GymManagement/
├── Data/
│   ├── GymDbContext.cs        # EF Core database context
│   └── DbInitializer.cs       # Seed data
├── Models/
│   ├── Member.cs              # Member entity
│   ├── MembershipPlan.cs      # Membership plan entity
│   ├── Payment.cs             # Payment entity
│   ├── Attendance.cs          # Attendance entity
│   └── Admin.cs               # Admin user entity
├── ViewModels/
│   ├── BaseViewModel.cs       # Base class with INotifyPropertyChanged
│   ├── MainViewModel.cs       # Shell navigation
│   ├── LoginViewModel.cs      # Authentication
│   ├── DashboardViewModel.cs  # Dashboard with charts
│   ├── MembersViewModel.cs    # Member management
│   ├── MembershipPlansViewModel.cs
│   ├── PaymentsViewModel.cs
│   ├── AttendanceViewModel.cs
│   └── AdminsViewModel.cs
├── Views/
│   ├── DashboardView.xaml     # Dashboard with stats & charts
│   ├── MembersView.xaml       # Members DataGrid with filters
│   ├── MembershipPlansView.xaml
│   ├── PaymentsView.xaml
│   ├── AttendanceView.xaml
│   └── AdminsView.xaml
├── Services/
│   ├── Navigation/            # View navigation
│   ├── Authentication/        # Login/logout
│   └── Entity Services/       # CRUD operations
├── Helpers/
│   └── RelayCommand.cs        # ICommand implementation
├── Converters/
│   └── Converters.cs          # Value converters
├── Resources/
│   └── Styles.xaml            # Custom styles
├── App.xaml                   # Theme configuration
├── App.xaml.cs                # DI container setup
└── MainWindow.xaml            # Shell with sidebar
```

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Windows 10/11

### Build and Run

1. **Clone or extract the project**

2. **Restore packages and build:**
   ```powershell
   cd c:\Users\abdo4\OneDrive\Desktop\gym\GymManagement
   dotnet restore
   dotnet build
   ```

3. **Run the application:**
   ```powershell
   dotnet run
   ```

4. **Login with default credentials:**
   - **Admin:** Username: `admin` | Password: `admin123`
   - **Staff:** Username: `staff` | Password: `staff123`

### Database

The SQLite database (`GymManagement.db`) is automatically created on first run with seed data including:
- 2 admin accounts
- 6 membership plans
- 8 sample members with payments and attendance records

## Default Credentials

| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Admin (Full Access) |
| staff | staff123 | Staff (Limited Access) |

## Sample Membership Plans

| Name | Duration | Price |
|------|----------|-------|
| Weekly Trial | 7 days | $9.99 |
| Monthly Basic | 30 days | $29.99 |
| Student Monthly | 30 days | $19.99 |
| Quarterly Standard | 90 days | $79.99 |
| Yearly Premium | 365 days | $249.99 |
| VIP Unlimited | 365 days | $499.99 |

## Recommended Improvements

1. **Export Features** - PDF/Excel export for reports
2. **Backup/Restore** - Database backup functionality
3. **Email Notifications** - Expiration reminders
4. **Photo Upload** - Member profile photos
5. **Barcode/QR Scanner** - For faster check-ins
6. **Multi-language Support** - Localization
7. **Dark/Light Theme Toggle** - User preference
8. **Audit Logging** - Track all changes
9. **Mobile Companion App** - For quick check-ins
10. **MSIX Installer** - For easy distribution

## Publishing

To create a self-contained executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The output will be in `bin\Release\net6.0-windows\win-x64\publish\`

## License

This project is provided as-is for educational and commercial use.
