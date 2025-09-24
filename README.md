# TvShowTracker API - Installation

## Prerequisites
.NET 8SDK
SQLITE (optional, if you want to inspect the database)

## Setup & Installation


1. **Clone the repository**
   ```bash
   git clone https://github.com/your-username/tvshow-tracker-api.git
   cd tvshow-tracker-api

2. Restore dependencies

    ```bash
    dotnet restore
    
3. Apply database migrations
    ```bash
    dotnet ef database update
    
This creates the SQLite database and tables automatically.

4. Run the API
   ```bash
    dotnet run
   
The API will start at http://localhost:5007.

5. Open Swagger UI
Navigate to http://localhost:5007/swagger/index.html to see and test all endpoints.
