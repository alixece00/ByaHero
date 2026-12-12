This data base is only dummy data meaning the records are simulated. The dataset will be reviewed 
and updated when additional verified transportation information becomes available through the FOI request.

## Database Tables 
The database contains the following tables: 
1. **Districts** - stores the 16 districts of Manila
2. **Places** - stores important places and destinations.
3. **Routes** - stores public transportation routes.
4. **Stops** - stores transportation stops and stations.
5. **Trips** - stores individual routes trips and directions.
6. **Trip_Stops** - connects trips to their stops and their sequence.
7. **Route_Shapes** - stores geographical coordinates used to represent routes.
8. **Signages** - stores vehicles signage information associated with routes.
9. **Dataset_Metadata** - stores the dataset version and update information.

## Table Relationships Overview 
The database uses identifiers to connect related records.
- **Districts -> Places**: a district can contain multiple places.
- **Districts -> Stops**: a district can contain multiple transportation stops.
- **Districts -> Routes**: routes can reference their origin and destination districts.
- **Places -> Stops**: a stop may optionally be associated with a place.
- **Routes -> Trips**: a route can have multiple trips.
- **Routes -> Signages**: a route can have multiple signage entries.
- **Trips -> Trip_Stops**: a stop can appear in multiple trips.
- **Trips -> Route_Shapes**: trips can reference geographical route shapes through their Shape_ID.

## How the Database supports ByaHero
### FR-01 Signage Decoder and Route Compatibility Checker 
The backend uses the Signages and Routes tables to identify signage and retrieves its associated route.
Trip and stop information is used to check whether a route passes a user's requested destination.

### FR-03 Offline Route Saving 
The backed retrieves the transpo data from the database and returns it through the offline dataset API.
The mobile app can download this info and store it locally for offline access. 

## Backend Connection 
The database is accessed by the ASP.NET Core Web API using Entity Framework Core. 
**ByaHeroDbContext** is the database context and the connection string is configured in the backend 
project's **appsetting.json**
