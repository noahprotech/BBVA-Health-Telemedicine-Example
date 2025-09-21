# BBVA Health - Telemedicine Platform

A comprehensive telemedicine application built with .NET Core and Angular, featuring video consultations, appointment scheduling, prescription management, and FHIR integration for healthcare compliance.

## Features

### Core Functionality
- **Video Consultations**: Real-time video calls using Jitsi Meet integration
- **Appointment Scheduling**: Complete appointment management system
- **Prescription Management**: Digital prescription creation and tracking
- **Chat System**: Real-time messaging between doctors and patients
- **User Management**: Role-based access control (Doctor, Patient, Admin)

### Healthcare Compliance
- **FHIR R4 Integration**: Full compliance with healthcare data standards
- **GDPR/HIPAA Compliance**: Data encryption and audit logging
- **Security**: JWT authentication, role-based authorization
- **Audit Trail**: Comprehensive logging of all user actions

### Technology Stack
- **Backend**: .NET 8 Web API
- **Frontend**: Angular 17 with Material Design
- **Database**: SQL Server with Entity Framework Core
- **Video**: Jitsi Meet integration
- **Deployment**: Docker containerization

## Project Structure

```
BBVA-Health/
├── src/
│   ├── BBVA.Health.API/          # Web API project
│   ├── BBVA.Health.Core/         # Core entities and interfaces
│   └── BBVA.Health.Infrastructure/ # Data access and services
├── frontend/                     # Angular application
├── docker-compose.yml           # Docker orchestration
└── README.md
```

## Quick Start

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- Docker Desktop
- SQL Server (or use Docker)

### Using Docker (Recommended)

1. Clone the repository:
```bash
git clone <repository-url>
cd BBVA-Health
```

2. Start the application:
```bash
docker-compose up -d
```

3. Access the application:
- Frontend: http://localhost:4200
- API: http://localhost:7001
- API Documentation: http://localhost:7001/swagger

### Manual Setup

1. **Backend Setup**:
```bash
cd src/BBVA.Health.API
dotnet restore
dotnet ef database update
dotnet run
```

2. **Frontend Setup**:
```bash
cd frontend
npm install
npm start
```

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/logout` - User logout

### Appointments
- `GET /api/appointments` - Get appointments
- `POST /api/appointments` - Create appointment
- `PUT /api/appointments/{id}` - Update appointment
- `DELETE /api/appointments/{id}` - Delete appointment
- `POST /api/appointments/{id}/join` - Join video call

### Prescriptions
- `GET /api/prescriptions` - Get prescriptions
- `POST /api/prescriptions` - Create prescription
- `PUT /api/prescriptions/{id}` - Update prescription
- `DELETE /api/prescriptions/{id}` - Delete prescription

### Users
- `GET /api/users` - Get users
- `GET /api/users/doctors` - Get doctors
- `GET /api/users/patients` - Get patients
- `PUT /api/users/{id}` - Update user

## Configuration

### Environment Variables

#### API Configuration
- `ConnectionStrings__DefaultConnection` - Database connection string
- `JwtSettings__SecretKey` - JWT signing key
- `JwtSettings__Issuer` - JWT issuer
- `JwtSettings__Audience` - JWT audience
- `FhirSettings__BaseUrl` - FHIR server URL
- `VideoCallSettings__JitsiApiUrl` - Jitsi Meet API URL
- `EncryptionSettings__Key` - Data encryption key

#### Frontend Configuration
- `API_URL` - Backend API URL

## Security Features

### Data Protection
- AES-GCM encryption for sensitive data
- Password hashing with salt
- JWT token-based authentication
- Role-based authorization

### Compliance
- GDPR compliance with data audit logging
- HIPAA compliance for healthcare data
- FHIR R4 standard for healthcare interoperability
- Comprehensive audit trail

### Security Headers
- X-Frame-Options
- X-Content-Type-Options
- X-XSS-Protection
- Referrer-Policy

## Development

### Database Migrations
```bash
cd src/BBVA.Health.API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Running Tests
```bash
cd src/BBVA.Health.API
dotnet test
```

### Code Quality
- ESLint for frontend code quality
- C# code analysis rules
- Automated testing pipeline

## Deployment

### Production Deployment
1. Update environment variables for production
2. Build and push Docker images
3. Deploy using Docker Compose or Kubernetes
4. Configure SSL certificates
5. Set up monitoring and logging

### Environment-Specific Configuration
- Development: Local SQL Server, debug logging
- Staging: Containerized services, detailed logging
- Production: Managed database, minimal logging, monitoring

## Monitoring and Logging

### Application Logs
- Structured logging with Serilog
- File and console logging
- Log levels: Information, Warning, Error

### Health Checks
- Database connectivity
- External service availability
- Application health status

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For support and questions:
- Email: noahprotech@proton.me
- Create an issue in the repository
- Contact the development team
- Check the documentation

## Roadmap

### Upcoming Features
- Mobile application (React Native)
- Advanced analytics dashboard
- Integration with more FHIR servers
- AI-powered health insights
- Multi-language support

### Performance Improvements
- Caching layer implementation
- Database query optimization
- CDN integration
- Load balancing

---

**Note**: This is a demonstration project showcasing telemedicine application development with modern technologies and healthcare compliance standards.
