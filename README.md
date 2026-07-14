# Project 1: High-Performance Aggregator API (BFF)

## **Overview**
This project demonstrates a **Backend-for-Frontend (BFF)** pattern using ASP.NET Core, designed to aggregate data from multiple downstream microservices. It focuses on performance, maintainability, and clear separation of concerns.

## **Architectural Patterns**

### **1. Clean Architecture**
The solution is strictly divided into four layers:
- **Domain**: Contains core entities and business logic (POCOs).
- **Application**: Contains CQRS patterns, Interfaces, and Business Use Cases.
- **Infrastructure**: Handles external concerns like gRPC clients and DB access.
- **API (Presentation)**: The entry point, containing controllers and middleware.

### **2. CQRS with MediatR**
By using **MediatR**, we decouple the API controllers from the business logic. Commands and Queries are handled in the Application layer, making the code highly testable and preventing "Fat Controllers."

### **3. Protocol Selection (REST + gRPC)**
- **External**: Standard RESTful API for client compatibility.
- **Internal**: **gRPC** for high-speed, binary communication with internal services, reducing latency and payload size.

### **4. Custom Middleware**
- **Global Exception Handling**: Ensures a consistent JSON error response for all failures.
- **Request Profiling**: Automatically logs execution time for every request to identify performance bottlenecks in real-time.

---
## **How to Run**
1. Start the `DownstreamService.Grpc` project.
2. Start the `AggregatorBFF.API` project.
3. Navigate to `/api/products/{id}` to see the aggregated data.
