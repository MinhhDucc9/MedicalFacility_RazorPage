# PRN222 Medical Facility Management System

## Overview

A comprehensive medical facility management system built with ASP.NET Core Razor Pages, featuring user management, appointment scheduling, medical records, and facility administration.

## Features

### Core Functionality

- User authentication and authorization (Admin, Patient, Medical Expert)
- Medical facility and department management
- Medical expert scheduling and appointment booking
- Health records and medical history tracking
- Patient management and transaction processing
- Health articles and educational content
- Ratings and feedback system

### Search and Filter Functionality

The system now includes comprehensive search and filter capabilities across all major entities:

#### 1. Departments

- **Search**: By department name and description
- **Filter**: By active/inactive status
- **Sort**: By ID, name (ascending/descending)

#### 2. Medical Experts

- **Search**: By name, specialization, department, facility name, and address
- **Filter**: By department, price range, experience range
- **Sort**: By name, specialization, experience, price (ascending/descending)

#### 3. Diseases

- **Search**: By disease name, symptoms, description, and department
- **Filter**: By department
- **Sort**: By ID, name, department (ascending/descending)

#### 4. Medical Facilities

- **Search**: By facility name, service, facility type, and contact info
- **Filter**: By address
- **Sort**: By ID, name, type, service (ascending/descending)

### Technical Implementation

#### Repository Pattern

- Each entity has a dedicated repository with `SearchAndFilter` method
- Consistent interface across all repositories
- Efficient LINQ queries with proper includes for related data

#### Service Layer

- Business logic encapsulation
- Consistent method signatures for search and filter operations
- Proper error handling and validation

#### UI Components

- Bootstrap-based responsive search forms
- Real-time filtering with preserved pagination
- Clear and intuitive user interface
- Consistent styling across all pages

#### Pagination Integration

- Search and filter parameters preserved across page navigation
- Efficient data loading with proper page sizing
- Maintains user context during browsing

## Architecture

### Project Structure

```
PRN222_Medical_Facility/
├── MedicaiFacility/                 # Main web application
│   ├── Pages/                       # Razor Pages
│   ├── ViewModel/                   # View models
│   └── wwwroot/                     # Static files
├── MedicaiFacility.BusinessObject/  # Entity models
├── MedicaiFacility.DataAccess/      # Data access layer
│   ├── IRepostory/                  # Repository interfaces
│   └── [Entity]Repository.cs        # Repository implementations
└── MedicaiFacility.Services/        # Business logic layer
    ├── IService/                    # Service interfaces
    └── [Entity]Service.cs           # Service implementations
```

### Data Flow

1. **User Input**: Search/filter parameters entered in UI
2. **Controller**: PageModel receives parameters via model binding
3. **Service**: Business logic processes search criteria
4. **Repository**: Database queries executed with LINQ
5. **View**: Results displayed with preserved pagination

## Usage Examples

### Basic Search

```
Search Term: "cardiology"
Filter By: "name"
Status: "Active"
```

### Advanced Filtering

```
Department: "Cardiology"
Min Price: 50.00
Max Price: 200.00
Min Experience: 5
Max Experience: 20
Sort By: "experience_desc"
```

### Address-based Search

```
Search Term: "hospital"
Address: "downtown"
Sort By: "name"
```

## Benefits

1. **Improved User Experience**: Quick access to relevant information
2. **Better Performance**: Efficient database queries with proper indexing
3. **Scalability**: Consistent pattern across all entities
4. **Maintainability**: Clean separation of concerns
5. **Flexibility**: Multiple search criteria and sorting options

## Future Enhancements

- Full-text search capabilities
- Advanced filtering with multiple criteria combinations
- Search result highlighting
- Search history and saved searches
- Export filtered results
- Real-time search suggestions

## Getting Started

1. Clone the repository
2. Configure database connection in `appsettings.json`
3. Run database migrations
4. Build and run the application
5. Access the admin panel to manage entities with search and filter functionality

## Contributing

Please follow the established patterns when adding new entities:

1. Implement `SearchAndFilter` method in repository interface
2. Add implementation in repository class
3. Update service interface and implementation
4. Modify page model to handle search parameters
5. Add search UI to the view
6. Update pagination to preserve search context

## License

This project is licensed under the MIT License.
