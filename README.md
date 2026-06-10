# 🍕 Cheezious Management System — C# OOP Project Muhammaad Abdullah (2025-GA-63)

A **Windows Forms** desktop application for managing a fast food restaurant, built in **C#** following a **3-Tier Architecture** and all **SOLID principles**. The system handles menu items, orders, and data persistence through both a **MySQL database** and **file-based storage**.

Built as a university project for the **OOP course** at **UET (University of Engineering and Technology)** — Semester 2, BS CS (Gaming & Animation).

---

## 🖥️ Features

- 🍔 **Menu Management** — Add, view, and manage food items with name and price
- 📋 **Order Management** — Place and track customer orders
- 💾 **Dual Data Storage** — Supports both MySQL database and file-based (text file) data layers
- 🎨 **Custom GUI** — Yellow and black themed Windows Forms interface with GDI+ decorative background
- 🏗️ **Full OOP Design** — Abstract classes, inheritance, polymorphism, and interfaces throughout

---

## 🏗️ Architecture — 3-Tier Design

The project is split into **three layers**, each in its own folder:

| Layer | Naming | Responsibility |
|-------|--------|----------------|
| **Presentation Layer** | `UI` | Windows Forms — all forms and user interface |
| **Business Logic Layer** | `BL` | Rules, validation, processing logic |
| **Data Access Layer** | `DL` | Database and file-based data storage |

---

## 🧠 OOP Concepts Applied

### Four Pillars of OOP
- ✅ **Encapsulation** — Private fields, controlled access through methods
- ✅ **Inheritance** — `MenuItem` and `OrderItem` inherit from abstract base class `BaseItem`
- ✅ **Polymorphism** — Overridden methods behave differently per subclass
- ✅ **Abstraction** — Abstract base classes define contracts without implementation

### SOLID Principles
- ✅ **S — Single Responsibility** — Each class has one job (e.g., `DatabaseManager` only handles DB operations)
- ✅ **O — Open/Closed** — Base classes are open for extension, closed for modification
- ✅ **L — Liskov Substitution** — Subclasses can replace their parent classes safely
- ✅ **I — Interface Segregation** — Separate interfaces (`IMenuRepository`, `IOrderRepository`) instead of one large interface
- ✅ **D — Dependency Inversion** — Business layer depends on interfaces, not concrete implementations (injected via dual constructors)

---

## 🗄️ Database Integration

- **Database:** MySQL
- Stores menu items and orders persistently
- Switchable with a file-based data layer — same BL works with either DL implementation

**Tables used:**
```sql
CREATE TABLE menu_items (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100),
    price DECIMAL(10,2)
);

CREATE TABLE orders (
    id INT AUTO_INCREMENT PRIMARY KEY,
    item_name VARCHAR(100),
    quantity INT,
    total DECIMAL(10,2)
);
```

---

## 🛠️ Technologies Used

- **Language:** C#
- **IDE:** Visual Studio
- **Framework:** .NET (Windows Forms Application)
- **Database:** MySQL
- **Library:** MySql.Data (MySQL Connector for .NET)
- **GUI Rendering:** GDI+ (System.Drawing) for custom background

---

## 📁 Project Structure

```
OOP_application/
└── applicationGUIwithsolidprincipal/
    ├── UI/
    │   ├── MainForm.cs          # Main dashboard form
    │   ├── MenuForm.cs          # Menu management form
    │   └── OrderForm.cs         # Order placement form
    ├── BL/
    │   ├── MenuManager.cs       # Business logic for menu
    │   └── OrderManager.cs      # Business logic for orders
    ├── DL/
    │   ├── IMenuRepository.cs   # Interface for menu data access
    │   ├── IOrderRepository.cs  # Interface for order data access
    │   ├── DatabaseMenuRepo.cs  # MySQL implementation
    │   ├── DatabaseOrderRepo.cs # MySQL implementation
    │   ├── FileMenuRepo.cs      # File-based implementation
    │   └── FileOrderRepo.cs     # File-based implementation
    └── Models/
        ├── BaseItem.cs          # Abstract base class
        ├── MenuItem.cs          # Inherits BaseItem
        └── OrderItem.cs         # Inherits BaseItem
```

---

## 🚀 How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/abduu-codes/OOP_application.git
   ```

2. Open the solution in **Visual Studio**.

3. Install the MySQL NuGet package:
   ```
   Tools → NuGet Package Manager → Manage NuGet Packages
   Search: MySql.Data → Install
   ```

4. Set up your MySQL database:
   ```sql
   CREATE DATABASE cheezious_db;
   USE cheezious_db;
   -- Then run the table creation SQL above
   ```

5. Update the connection string in `DatabaseManager.cs` with your MySQL credentials:
   ```csharp
   string connectionString = "server=localhost;port=3306;database=cheezious_db;user=root;password=yourpassword;";
   ```

6. Press **F5** to build and run the application.

---

## 🎨 UI Design

- **Theme:** Yellow (`#FFD700`) and Black — inspired by the Cheezious brand
- **Background:** Custom GDI+ painted decorative pattern on the main form
- **Layout:** Panel-based navigation with clearly separated sections for menu and orders

---

## 👤 Author

**Abduu**
- GitHub: [@abduu-codes](https://github.com/abduu-codes)
- University: UET — BS CS (Gaming & Animation), Semester 2

---

## 📝 License

This project is for **educational purposes** only.
