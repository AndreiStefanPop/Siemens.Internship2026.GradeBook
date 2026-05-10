# SOLID Violations - Siemens.Internship2026.GradeBook

## What is SOLID

SOLID is a set of 5 principles for writing clean object-oriented code. They help keep the codebase easy to understand, extend, and maintain.

- S - Single Responsibility Principle
- O - Open/Closed Principle
- L - Liskov Substitution Principle
- I - Interface Segregation Principle
- D - Dependency Inversion Principle

---

## Violations found and fixed

### 1. Single Responsibility Principle (SRP)

**File:** Controllers/ItemController.cs, method GetAll()

**Problem:** The controller was doing three things at once: handling the HTTP request, calculating statistics (total count, average value), and logging to the console with Console.WriteLine. A controller should only be responsible for routing requests and returning responses.

**Fix:** Removed the statistics calculation and Console.WriteLine calls from the controller. Business logic was moved to ItemService. The controller now only delegates to the service and returns the result.

---

### 2. Single Responsibility Principle (SRP)

**File:** Controllers/ItemController.cs, methods GetAll() and GetById()

**Problem:** The controller was doing logging directly via Console.WriteLine. Logging is a separate concern and does not belong in a controller.

**Fix:** Removed all Console.WriteLine calls. In a production project, ILogger would be injected instead.

---

### 3. Interface Segregation Principle (ISP)

**File:** Interfaces/IItemReader.cs

**Problem:** The interface IItemReader mixed data access concerns with no separation between reading data and applying business rules. The name IItemReader is also too vague and does not communicate intent clearly.

**Fix:** Replaced IItemReader with two interfaces: IItemRepository for data access and IItemService for business logic. Each interface has a clear and specific purpose.

---

### 4. Dependency Inversion Principle (DIP)

**File:** Repositories/ItemRepository.cs

**Problem:** The repository depended on a hardcoded in-memory list (List<Item>). This is a low-level implementation detail baked directly into the class. High-level modules should not depend on low-level details.

**Fix:** ItemRepository now receives an HttpClient via constructor injection and fetches data from an external endpoint. The data source is an injected dependency, not a hardcoded one.

---

### 5. Dependency Inversion Principle (DIP)

**File:** Repositories/ItemRepository.cs, fields _items and _nextId

**Problem:** The fields were declared as protected and the methods as virtual, suggesting that subclasses should inherit and override the implementation. This is coupling through inheritance instead of coupling through interfaces.

**Fix:** ItemRepository no longer has protected fields or virtual methods. Extensibility is achieved through the IItemRepository interface, not through inheritance.

---

### 6. Open/Closed Principle (OCP)

**File:** Program.cs, overall architecture

**Problem:** Without a service layer, adding any new business operation (filtering, pagination, etc.) would require modifying the existing controller. The code was not open for extension without modification.

**Fix:** Introduced IItemService and ItemService. New business methods like GetTopPassingActiveAsync can be added without touching the controller or the repository.

---

### 7. Naming

**Files:** Models/Item.cs, Interfaces/IItemReader.cs, Repositories/ItemRepository.cs, Controllers/ItemController.cs

**Problem:** The project is called GradeBook and the domain is grades, but the interface used the name IItemReader which is generic and does not reflect the domain.

**Fix:** IItemReader was replaced with IItemRepository and IItemService. The class names Item, ItemRepository, and ItemController were kept as they were in the original project since renaming them would change the API route from api/item to something else.

---

## Changes applied

1. Upgraded target framework from .NET 8 to .NET 10 in the .csproj file.
2. Introduced ItemService implementing IItemService to encapsulate business logic.
3. Added new endpoint GET /api/item/passing/top/{n} which returns the first N items that are both active and have a value greater than or equal to 5.
4. Refactored ItemRepository to fetch data from an external Gist endpoint using an injected HttpClient instead of using an in-memory list.
5. Updated Program.cs to register IItemRepository, ItemRepository, IItemService, and ItemService via dependency injection.

---

## Endpoints

- GET /api/item - returns all items
- GET /api/item/{id} - returns a single item by id
- GET /api/item/passing/top/{n} - returns the first N active items with value >= 5
