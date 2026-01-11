# Library Management System 📚

Complete ASP.NET-based library management system with book issuing, member management, and syllabus distribution.

[![ASP.NET](https://img.shields.io/badge/ASP.NET-4.0-blue)](https://dotnet.microsoft.com/apps/aspnet)
[![VB.NET](https://img.shields.io/badge/VB.NET-2010-green)](https://docs.microsoft.com/en-us/dotnet/visual-basic/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)](https://www.microsoft.com/en-us/sql-server)

## 🚀 Quick Start

### Prerequisites
- Visual Studio 2010 or higher
- .NET Framework 4.0+
- SQL Server LocalDB or SQL Server Express
- IIS Express

### Installation
```bash
# Clone repository
git clone https://github.com/Yashraj-Coll/library-management-system
cd library-management-system

# Open solution in Visual Studio
# Double-click Onlin_Library_Management_system.sln

# Database will auto-attach (LMS_DB.mdf)

# Build and run (F5)
```

Application will start at: `http://localhost:port/Admin_Login.aspx`

## 📁 Project Architecture

### Technology Stack
- **Frontend:** ASP.NET Web Forms
- **Backend:** VB.NET .NET Framework 4.0
- **Database:** SQL Server LocalDB (LMS_DB.mdf)
- **UI Pattern:** Master Pages
- **Authentication:** Session-based

### Key Components
- **Admin Module** - Complete library administration
- **Member Module** - Member portal for book operations
- **Book Management** - Add, delete, and track books
- **Issue/Return System** - Book borrowing workflow
- **Syllabus Management** - Upload and download syllabus

## ✨ Complete Feature Set

### 👨‍💼 Admin Features

#### Book Management
- **Add Books** - Add new books to library catalog
- **View Books** - Browse all available books
- **Delete Books** - Remove books from system
- **Book Records** - Complete book history and status
- **Search Books** - Find books by various criteria

#### Member Management
- **View Members** - See all registered members
- **Member Records** - Complete member history
- **Member Activity** - Track member borrowing patterns
- **Search Members** - Find members by ID or name

#### Syllabus Management
- **Add Syllabus** - Upload course syllabus files
- **View Syllabus** - Browse all uploaded syllabi
- **Syllabus Records** - Track syllabus downloads
- **Manage Syllabus** - Update or delete syllabus files

#### Reports & Records
- **All Records** - Complete system activity log
- **Issue Records** - Track all book issues
- **Return Records** - Track all book returns
- **Member Activity** - Detailed member reports
- **Book Statistics** - Availability and demand reports

### 👨‍🎓 Member Features

#### Book Operations
- **Browse Books** - View available library books
- **Issue Books** - Borrow books from library
- **Return Books** - Return borrowed books
- **My Books** - View currently issued books
- **Book History** - Past borrowing history

#### Syllabus Features
- **Download Syllabus** - Access course syllabus files
- **View Syllabus** - Browse available syllabi
- **Syllabus Search** - Find syllabus by course

#### Account Management
- **Member Profile** - View personal information
- **Account History** - Complete activity log
- **Update Details** - Modify account information

### 🔐 Security Features
- **Admin Authentication** - Secure admin login
- **Session Management** - Protected member sessions
- **Access Control** - Role-based permissions
- **Data Validation** - Input sanitization

## 🛠️ Technology Stack

### Frontend
```
Framework:         ASP.NET Web Forms
Language:          VB.NET
Master Pages:      Main_MasterPage.master, Admin_MasterPage.master
Styling:           CSS3 (Style.css)
```

### Backend
```
Language:          VB.NET (Visual Basic .NET)
Framework:         .NET Framework 4.0
Data Access:       ADO.NET
Connection:        SqlConnection, SqlCommand, SqlDataAdapter
```

### Database
```
Database:          SQL Server LocalDB
File:              LMS_DB.mdf
Provider:          System.Data.SqlClient
Connection:        Integrated Security
```

## 📦 Database Schema

### Main Tables

**Books**
```sql
- BookID (PK)
- BookName
- Author
- Publisher
- Quantity
- AvailableQty
- Category
- AddedDate
```

**Members**
```sql
- MemberID (PK)
- MemberName
- Email
- Phone
- Address
- RegistrationDate
- Status
```

**IssueBook**
```sql
- IssueID (PK)
- BookID (FK)
- MemberID (FK)
- IssueDate
- ReturnDate
- DueDate
- Status
```

**Syllabus**
```sql
- SyllabusID (PK)
- CourseName
- FileName
- FilePath
- UploadDate
- Department
```

**Admin**
```sql
- AdminID (PK)
- Username
- Password
- Role
```

## 📚 Project Structure
```
library-management-system/
├── Admin Pages/
│   ├── Admin_Login.aspx              - Admin authentication
│   ├── Admin_Welcome.aspx            - Admin dashboard
│   ├── Admin_Add_Books.aspx          - Add new books
│   ├── Admin_Delete_Book.aspx        - Remove books
│   ├── Admn_Book_Record.aspx         - Book records
│   ├── Admin_Member_Record.aspx      - Member records
│   ├── Admin_Add_Syllabus.aspx       - Upload syllabus
│   ├── Admin_Syllabus_Record.aspx    - Syllabus records
│   ├── Admin_Add_Records.aspx        - Add records
│   ├── Admin_All_Record.aspx         - View all records
│   └── Admin_Record.aspx             - System records
├── Member Pages/
│   ├── Member_Create.aspx            - Member registration
│   ├── Member_Home.aspx              - Member dashboard
│   ├── Member_Welcome.aspx           - Member portal
│   ├── Library_Books.aspx            - Browse books
│   ├── Issue_Book.aspx               - Issue books
│   ├── Return_Book.aspx              - Return books
│   └── Member_Download_Syllabus.aspx - Download syllabus
├── Master Pages/
│   ├── Main_MasterPage.master        - Public layout
│   └── Admin_MasterPage.master       - Admin layout
├── Database/
│   ├── LMS_DB.mdf                    - SQL Server database
│   └── LMS_DB_log.LDF                - Database log
├── Styles/
│   └── Style.css                     - Application styles
├── Config/
│   └── Web.config                    - Application configuration
└── Onlin_Library_Management_system.sln - Visual Studio solution
```

## 🔐 Configuration

### Database Connection

Connection string in `Web.config`:
```xml
<connectionStrings>
  <add name="ConnectionString"
       connectionString="Data Source=(LocalDB)\MSSQLLocalDB;
                         AttachDbFilename=|DataDirectory|\LMS_DB.mdf;
                         Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Default Page
```xml
<defaultDocument>
  <files>
    <add value="Admin_Login.aspx"/>
  </files>
</defaultDocument>
```

## 📸 Screenshots

### 🔐 Admin Module

#### Admin Login
![Admin Login](docs/screenshots/admin-login.png)
*Secure administrator authentication*

#### Admin Dashboard
![Admin Dashboard](docs/screenshots/admin-welcome.png)
*Admin control panel with navigation to all modules*

#### Add Books
![Add Books](docs/screenshots/add-books.png)
*Add new books to library catalog*

#### Book Records
![Book Records](docs/screenshots/book-records.png)
*View and manage all library books*

#### Member Records
![Member Records](docs/screenshots/member-records.png)
*View and manage library members*

#### Add Syllabus
![Add Syllabus](docs/screenshots/add-syllabus.png)
*Upload course syllabus files*

---


## 🎯 Key Features Explained

### Book Issuing System
- **Availability Check** - Verifies book availability before issue
- **Due Date Tracking** - Automatic due date calculation
- **Member Validation** - Checks member eligibility
- **Issue Limit** - Enforces maximum books per member
- **Real-time Updates** - Updates availability instantly

### Return System
- **Overdue Detection** - Calculates late returns
- **Fine Calculation** - Computes late fees (if applicable)
- **Status Update** - Updates book and member status
- **Return Confirmation** - Generates return receipt

### Syllabus Management
- **File Upload** - Supports PDF, DOC, DOCX
- **Course-wise Organization** - Categorized by department
- **Download Tracking** - Monitors syllabus downloads
- **Version Control** - Manages syllabus updates

## 🧪 Testing

### Admin Workflow
1. Login to admin panel
2. Add books to library
3. View book records
4. Add member
5. Check all records

### Member Workflow
1. Register as member
2. Browse available books
3. Issue books
4. Return books
5. Download syllabus

## 🤝 For Recruiters & Engineers

### Quick Demo
1. Open solution in Visual Studio
2. Database will auto-attach
3. Build and run (F5)
4. Login as admin (setup required)
5. Test all modules

### Project Highlights
- **Built:** ASP.NET VB.NET project for library automation (2019-2020)
- **Problem Solved:** Manual library management and book tracking
- **Architecture:** Master Pages with ADO.NET data access
- **Scale:** Supports multiple members and unlimited books

### Technical Decisions
- **VB.NET:** Rapid development and readability
- **SQL Server LocalDB:** Easy deployment and portability
- **Master Pages:** Consistent UI across modules
- **ADO.NET:** Direct database control and performance

### Code Quality
- **Parameterized Queries:** SQL injection prevention
- **Session Management:** Secure state tracking
- **Error Handling:** User-friendly error messages
- **Modular Design:** Separate pages for each function

## 🐛 Known Issues & Roadmap

### Current Limitations
- No email notifications
- Manual fine calculation
- Limited search functionality
- No barcode scanning

### Planned Features
- [ ] Email notifications for due dates
- [ ] Automated fine calculation
- [ ] Advanced search with filters
- [ ] Barcode integration
- [ ] Mobile app for members
- [ ] SMS alerts
- [ ] Online payment for fines
- [ ] E-book support
- [ ] Member dashboard analytics
- [ ] Report generation (PDF/Excel)

## 👨‍💻 Developer

**Yashraj**
- **Education:** BCA Graduate, Techno Main Salt Lake (2025)
- **LinkedIn:** https://linkedin.com/in/yashraj-singh-dev
- **Email:** yashrajsingh.mail@gmail.com
- **Portfolio:** 

### Other Projects
- **Online Examination System** - ASP.NET C# MCQ Platform
  - [Repository](https://github.com/Yashraj-Coll/online-examination-system)
- **ESCAPE** - OTT Streaming Platform
  - [Repository](https://github.com/Yashraj-Coll/escape-ott-platform)
- **MediConnect** - AI Healthcare Platform
  - [Main Docs](https://github.com/Yashraj-Coll/mediconnect)
  - [Backend](https://github.com/Yashraj-Coll/mediconnect-backend)
  - [Frontend](https://github.com/Yashraj-Coll/mediconnect-frontend)

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- Microsoft ASP.NET documentation
- .NET Framework community
- SQL Server documentation
- RKMSCC faculty

---

**⭐ If you find this project helpful, please star the repository!**