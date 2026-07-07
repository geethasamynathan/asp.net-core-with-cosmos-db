# ASP.NET Core Web API CRUD with Azure Cosmos DB (Step-by-Step)

## Objective

Build a simple ASP.NET Core Web API using Visual Studio 2022 and Azure
Cosmos DB (NoSQL) to perform CRUD operations.

------------------------------------------------------------------------

## Prerequisites

-   Visual Studio 2022
-   .NET 8 SDK
-   Azure Subscription
-   Azure Cosmos DB Account
-   Basic C# knowledge

------------------------------------------------------------------------

# Step 1: Create Azure Cosmos DB

1.  Sign in to the Azure Portal.
2.  Click **Create a resource**.
3.  Search for **Azure Cosmos DB**.
4.  Select **Azure Cosmos DB for NoSQL**.
5.  Click **Create**.
6.  Fill in:
    -   Resource Group: `rg-cosmos-demo`
    -   Account Name: `product-cosmos-demo`
    -   Region: Nearest region
    -   Capacity Mode: **Serverless** (recommended for demos)
7.  Click **Review + Create** and then **Create**.

------------------------------------------------------------------------

# Step 2: Create Database and Container

Open the Cosmos DB account.

Go to **Data Explorer**.

Create:

-   Database: `ProductDb`
-   Container: `Products`
-   Partition Key: `/category`

Hierarchy:

    Cosmos Account
        └── Database
                └── Container
                        └── Items (JSON Documents)

------------------------------------------------------------------------

# Step 3: Get the Connection Details

Navigate to:

Settings → Keys

Copy:

-   URI (Account Endpoint)
-   Primary Key

Example:

``` json
"CosmosDb": {
  "AccountEndpoint": "https://your-account.documents.azure.com:443/",
  "AccountKey": "your-primary-key",
  "DatabaseName": "ProductDb",
  "ContainerName": "Products"
}
```

------------------------------------------------------------------------

# Step 4: Create ASP.NET Core Web API

1.  Open Visual Studio 2022
2.  Create **ASP.NET Core Web API**
3.  Project Name: `CosmosProductApi`
4.  Framework: .NET 8
5.  Enable OpenAPI (Swagger)

------------------------------------------------------------------------

# Step 5: Install NuGet Package

    Install-Package Microsoft.Azure.Cosmos

------------------------------------------------------------------------

# Step 6: appsettings.json

``` json
{
  "CosmosDb": {
    "AccountEndpoint": "https://your-account.documents.azure.com:443/",
    "AccountKey": "your-primary-key",
    "DatabaseName": "ProductDb",
    "ContainerName": "Products"
  }
}
```

------------------------------------------------------------------------

# Step 7: Product Model

``` csharp
using Newtonsoft.Json;

public class Product
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonProperty("name")]
    public string Name { get; set; } = "";

    [JsonProperty("category")]
    public string Category { get; set; } = "";

    [JsonProperty("price")]
    public decimal Price { get; set; }
}
```

------------------------------------------------------------------------

# Step 8: ProductService

-   Create `CosmosClient`
-   Get the container
-   Implement:
    -   GetAllAsync()
    -   GetByIdAsync()
    -   CreateAsync()
    -   UpdateAsync()
    -   DeleteAsync()

Use `PartitionKey(product.Category)` for create/update and the same
category value for read/delete.

------------------------------------------------------------------------

# Step 9: Register Service

``` csharp
builder.Services.AddSingleton<ProductService>();
```

------------------------------------------------------------------------

# Step 10: ProductsController

Create endpoints:

-   GET `/api/products`
-   GET `/api/products/{id}/{category}`
-   POST `/api/products`
-   PUT `/api/products/{id}`
-   DELETE `/api/products/{id}/{category}`

------------------------------------------------------------------------

# Step 11: Test with Swagger

Run the project.

POST:

``` json
{
  "name":"Laptop",
  "category":"Electronics",
  "price":55000
}
```

Then test GET, PUT and DELETE using the generated **id** and
**category**.

------------------------------------------------------------------------

# Cosmos DB Concepts

-   **Account**: Top-level Azure Cosmos DB resource.
-   **Database**: Logical grouping of containers.
-   **Container**: Collection of JSON documents.
-   **Item**: Individual JSON document.
-   **Partition Key**: Distributes data for scalability. This demo uses
    `/category`.

------------------------------------------------------------------------

# Project Structure

    CosmosProductApi
    │
    ├── Controllers
    │   └── ProductsController.cs
    ├── Models
    │   └── Product.cs
    ├── Services
    │   └── ProductService.cs
    ├── appsettings.json
    ├── Program.cs

------------------------------------------------------------------------

# Expected Flow

Client → Swagger → Controller → ProductService → Cosmos DB → JSON
Documents

------------------------------------------------------------------------

# Next Enhancements

-   Validation
-   Repository Pattern
-   Dependency Injection
-   Pagination
-   Search
-   Sorting
-   Soft Delete
-   Logging
-   Exception Handling
-   JWT Authentication
-   Azure App Service Deployment
