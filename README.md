This branch covers two features:
FR-01 Signage Decoder and Route Compatibility Checker 
FR-03 Offline Route Saving 

The backend communicates with the Android mobile application through HTTP request and JSON responses.
It accesses the SQL Server database entity using Entity Framework Core 

## Technologies Used 
- **C#**: backend programming language
- **ASP.NET Core Web API**: development of REST API endpoints
- **EF Core**: object-relational mapping (ORM)
- **Microsoft SQL Server**: database management system
- **SSMS**: database adminstration
- **Postman**: API testing
- **Visual Studio**: backend development

## Backend Directories Overview
- **Controllers**: receive HTTP request and return HTTP responses.
- **Services**: handle application logic and database operations.
- **DTOs**: define the data sent to and and returned from the API.
- **Models**: represent database entities.
- **Data**: contains the EF Core database context.
The services are registered in Program.cs using dependency injection.

## Backend Features 
### FR-01 Signage Decoder and Route Compatibility
Available endpoints: 
- **/api/Signage/decode** (tested) 
  - Method: POST 
  - decodes a signage input and retrieves its associated route info.
- **/api/Signage/check-compatibility** (tested)
  - Method: POST
  - check whether the identified route passes the specified destination.
 
### FR-03 Offline Route Saving 
Available endpoints: 
- **/api/OfflineRoutes/version** (tested)
  - Method: GET
  - retrieves the current dataset version and update information.
- **/api/OfflineRoutes/download** (tested)
  - retrieves the complete offline transportation dataset. 

## Development Notes
- The Android application is responsible for implementing local storage and offline dataset retrieval.
- The backend and frontend communicate thru HTTP request and JSON responses.
- The current dataset is dummy data. 







