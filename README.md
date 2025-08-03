# HCMUE CINEMA - Cinema Management System

## 📋 Overview

HCMUE CINEMA is a desktop cinema management application developed using Windows Forms (.NET Framework 4.8). The system provides a comprehensive solution for cinema management, from movie management, screening rooms, schedules to ticket booking and online payment.

## 🚀 Key Features

### 🔐 Authentication & Authorization System
- Secure login with BCrypt encryption
- User role management (Admin/Staff)
- Session management

### 🎬 Movie Management
- Add, edit, delete movie information
- Upload images and video trailers
- Manage movie genres and attributes
- Set ticket prices by customer type

### 🏢 Cinema Room Management
- Create and configure screening rooms
- Custom seat layout design
- Seat classification (Regular, VIP)
- Room status management

### 📅 Schedule Management
- Create movie schedules
- Manage showtimes
- Schedule conflict detection

### 🎫 Ticket Booking System
- Intuitive seat selection interface
- Online ticket booking
- Customer information management
- Electronic ticket printing

### 💳 Online Payment
- PayOS payment gateway integration
- Secure and fast payment processing
- Payment status tracking

### 📊 Reports & Analytics
- Revenue statistics by time period
- Ticket sales reports
- Movie performance analysis
- Overview dashboard

### 👥 User Management
- Staff account management
- Access permission control
- User activity tracking

## 🛠️ Technologies Used

### Frontend
- **Windows Forms (.NET Framework 4.8)** - Desktop interface
- **Guna.UI2.WinForms** - Modern UI components library
- **Guna.Charts.WinForms** - Charts and statistics

### Backend & Database
- **Entity Framework 6.5.1** - ORM framework
- **SQL Server** - Primary relational database
- **MongoDB** - NoSQL database for additional data storage
- **BCrypt.Net-Next** - Password encryption

### External APIs & Services
- **Cloudinary** - Image/video storage and management
- **PayOS** - Online payment gateway
- **iTextSharp** - PDF generation and export

### Main Packages
```xml
<package id="Guna.UI2.WinForms" version="2.0.4.7" />
<package id="CloudinaryDotNet" version="1.27.6" />
<package id="EntityFramework" version="6.5.1" />
<package id="BCrypt.Net-Next" version="4.0.3" />
<package id="iTextSharp" version="5.5.13.4" />
<package id="MongoDB.Driver" version="2.x.x" />
```

## 📁 Project Structure

```
WF_CinemaSummer2025/
├── UIs/                    # User interfaces
│   ├── Auth/              # Authentication
│   ├── Movie/             # Movie management
│   ├── Room/              # Room management
│   ├── Schedule/          # Schedule management
│   ├── Dashboard/         # Statistics
│   ├── Admin/             # User management
│   └── Form_Helper/       # Helper forms
├── Services/              # Business logic
├── Repositories/          # Data access layer
├── Helpers/               # Utilities and extensions
└── Models/                # Data models
```

## 🖼️ Application Screenshots

### Login
![Login](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194678/Screenshot_2025-08-03_110528_hoafcf.png)

### Movie List
![Movie List](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194678/Screenshot_2025-08-03_110442_xyafp6.png)

### Add Movie
![Add Movie](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194678/Screenshot_2025-08-03_110249_bts9s8.png)

### Room Management
![Room Management](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194678/Screenshot_2025-08-03_110458_yv8t9a.png)

### Add Room
![Add Room](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194678/Screenshot_2025-08-03_110511_ulphzo.png)

### Schedule Management
![Schedule Management](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194680/Screenshot_2025-08-03_110937_miasjh.png)

### Ticket Booking
![Booking](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194680/Screenshot_2025-08-03_110836_znzqry.png)

### Payment
![Payment](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194680/Screenshot_2025-08-03_110915_mbjd0r.png)

### Ticket List
![Ticket List](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194680/Screenshot_2025-08-03_110801_dlqcbq.png)

### Statistics & Reports
![Statistics 1](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194678/Screenshot_2025-08-03_110546_tv27ab.png)
![Statistics 2](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194679/Screenshot_2025-08-03_110557_fnz1zd.png)
![Statistics 3](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194679/Screenshot_2025-08-03_110611_fc8mnq.png)
![Statistics 4](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194679/Screenshot_2025-08-03_110637_wjzblm.png)
![Statistics 5](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194679/Screenshot_2025-08-03_110627_urdufe.png)

### User Management
![User Management](https://res.cloudinary.com/dvxnesld4/image/upload/v1754194679/Screenshot_2025-08-03_110702_xyf8nr.png)

## ⚠️ System Limitations

### Data Integrity Issues
- **Dual Database Architecture**: The system uses both SQL Server and MongoDB for data storage, which creates challenges in maintaining data consistency and integrity across different database systems.

### Security Concerns
- **UI-Based Authorization**: The authorization system relies primarily on UI-level restrictions rather than robust backend security measures.
- **Limited Access Control**: Role-based permissions are enforced at the presentation layer, which may be vulnerable to bypass attempts.
- **Authentication Weaknesses**: Session management and token validation could be strengthened for better security.

### Technical Debt
- **Database Synchronization**: Manual synchronization required between SQL Server and MongoDB data.
- **Error Handling**: Limited error recovery mechanisms for cross-database operations.
- **Scalability**: Current architecture may face challenges when scaling to handle larger datasets (.NET Framework).

## ⚙️ Configuration

### Database Connection
```xml
<connectionStrings>
  <add name="demo_wfsummerEntities" 
       connectionString="metadata=res://*/Repositories.DatabaseModel.csdl|res://*/Repositories.DatabaseModel.ssdl|res://*/Repositories.DatabaseModel.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=SERVER_NAME;initial catalog=demo_wfsummer;integrated security=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework&quot;" 
       providerName="System.Data.EntityClient" />
</connectionStrings>
```

### External Services
```xml
<appSettings>
  <!-- Cloudinary Configuration -->
  <add key="CloudinaryCloudName" value="YOUR_CLOUD_NAME" />
  <add key="CloudinaryApiKey" value="YOUR_API_KEY" />
  <add key="CloudinaryApiSecret" value="YOUR_API_SECRET" />
  
  <!-- PayOS Configuration -->
  <add key="PayOSClientId" value="YOUR_CLIENT_ID" />
  <add key="PayOSApiKey" value="YOUR_API_KEY" />
  <add key="PayOSChecksumKey" value="YOUR_CHECKSUM_KEY" />
  <add key="PayOSBaseUrl" value="https://api-merchant.payos.vn" />
  
  <!-- MongoDB Configuration -->
  <add key="MongoDBConnectionString" value="YOUR_MONGODB_CONNECTION_STRING" />
  <add key="MongoDBDatabaseName" value="YOUR_DATABASE_NAME" />
</appSettings>
```

## 🚀 Installation & Setup

1. **System Requirements:**
   - .NET Framework 4.8
   - SQL Server 2019 or later
   - MongoDB 4.4 or later
   - Visual Studio 2019/2022

2. **Installation:**
   ```bash
   git clone [repository-url]
   cd WF_CinemaSummer2025
   ```

3. **Database Setup:**
   - Create SQL Server database `demo_wfsummer`
   - Set up MongoDB instance
   - Update connection strings in `App.config`
   - Run Entity Framework migrations

4. **External Services Configuration:**
   - Register Cloudinary and PayOS accounts
   - Update API keys in `App.config`

5. **Build & Run:**
   - Open solution in Visual Studio
   - Restore NuGet packages
   - Build and run the application

## 👨‍💻 Author

**Trịnh Trung Hiển**  
Student ID: 48.01.104.041  
Ho Chi Minh City University of Education (HCMUE)

## 📄 License

This project is developed for educational and research purposes.
