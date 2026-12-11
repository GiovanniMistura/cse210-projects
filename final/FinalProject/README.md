# Money Tracker App (CSE 210 Final Project)

A C# console application for personal finance tracking built with .NET 10.0. The **Money Tracker App** lets users manage an account balance, organize spending into budgeted categories, record one-time expenses, recurring subscriptions, and income, inspect upcoming bills, generate visual category spending reports, and save or load their data using JSON files.

---

## Features

- **Account Setup & Balance Tracking**: Create an account with a username and starting balance, or load an existing JSON save file on startup. The current balance is displayed at the top of the main menu and updated as transactions are added, modified, or removed.
- **Three Transaction Types**:
  - **One-Time Transactions**: Single expenses linked to a user-selected category; automatically deduct from the account balance and add to the category's spending total.
  - **Subscription Transactions**: Recurring monthly bills (configured with a monthly interval, e.g., `1` for every month, `2` for every two months) with a start date and last-billed date. Due subscription charges are automatically applied on startup via `UpdateBalanceFromSubscriptions()`.
  - **Income Transactions**: Earnings automatically assigned to the default `"Income"` category; add to the account balance.
- **Category & Budget Management**: Create custom spending categories with dollar spending limits, view all categories, and remove unused categories (protected against deleting categories currently referenced by transactions).
- **Transaction Management**: View indexed transactions, add new ones, modify existing amounts/descriptions/categories/recurrences, or delete transactions with automatic balance adjustments.
- **Upcoming Bills View**: Displays all active subscriptions with their descriptions, amounts, and calculated next billing dates.
- **Spending Report**: Prints a 30-character ASCII progress bar (`#` / `-`) for each category comparing total spending against its spending limit, flagging categories with `OVER LIMIT` when exceeded.
- **JSON Persistence**: Save and load the full application state (`Account`, `Categories`, and `Transactions`) using `System.Text.Json` with polymorphic transaction serialization.

---

## Prerequisites & Running the Program

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (targets `net10.0` in [FinalProject.csproj](FinalProject.csproj))

### Build & Run
From the `FinalProject` directory:

```bash
dotnet build
dotnet run
```

When prompted at startup:
- Enter `y` to load an existing save file (for example, `test_file.json` included in the project directory).
- Enter `n` to create a new account and set up your initial spending categories.

---

## Usage Walkthrough

### 1. Startup
```text
Welcome to the the Money Tracker App!

Do you want to load a file? [y/n]
```
- **Loading a file (`y`)**: Prompts for the `.json` filename and restores your account, categories, and transactions.
- **New session (`n`)**:
  1. Prompts for a username and initial balance in dollars.
  2. Automatically creates a default `"Income"` category (with a `0` spending limit).
  3. Loops to let you add one or more custom categories with spending limits.
- Before entering the menu, `UpdateBalanceFromSubscriptions()` checks any loaded subscriptions and processes billing cycles up to today's date.

### 2. Main Menu Options
| Option | Action | Description |
| :--- | :--- | :--- |
| `1` | Add a transaction | Choose One-Time (`1`), Subscription (`2`), or Income (`3`), enter amount, description, category, and recurrence (if subscription). |
| `2` | Remove a transaction | Lists transactions by index and removes the selected entry, adjusting the account balance for one-time or income transactions. |
| `3` | Show Transactions | Displays all recorded transactions with their 0-based index. |
| `4` | Modify a Transaction | Updates a transaction's amount, description, category (for expenses), or recurrence (for subscriptions), and recalculates category spending/balance. |
| `5` | Add a category | Creates a new category with a name and spending limit. |
| `6` | Remove a category | Removes a category by index if no transactions reference it. |
| `7` | Show Categories | Lists all categories with their 0-based index, name, and spending limit. |
| `8` | Save in file | Saves transactions, categories, and account data to a `.json` file (automatically enforces the `.json` extension). |
| `9` | Load file | Loads transactions, categories, and account data from a `.json` file. |
| `10` | Check up coming bills | Lists all subscription transactions along with their next billing date. |
| `11` | Show Report | Renders the `Spending by Category` progress-bar report. |
| `12` | Quit | Exits the application. |

---

## Project Structure

| File | Responsibility |
| :--- | :--- |
| `Program.cs` | Entry point (`Main`), startup wizard/file load prompt, and main 12-option menu loop. |
| `TransactionsManager.cs` | Core application controller managing transactions, categories, balance updates, subscription billing updates, and delegation to `FileManager` and `Report`. |
| `Account.cs` | Stores `userName` and `moneyBalance`; provides balance display and `AddBalance` / `SubBalance` methods. |
| `Category.cs` | Stores `name`, `spendingLimit`, and `totalSpeding`, plus `Print()` and `Equals`/`GetHashCode` overrides. |
| `Transaction.cs` | Base transaction class (`amount`, `description`, `categoryName`) with `System.Text.Json` polymorphic type attributes and virtual `Print()`. |
| `OneTimeTransaction.cs` | Derived `Transaction` class for single expenses. |
| `IncomeTransaction.cs` | Derived `Transaction` class for income entries. |
| `SubscriptionTransaction.cs` | Derived `Transaction` class adding `startDate`, `recurrence` (months), `lastBillDate`, overridden `Print()`, and `NextBilling()` calculation. |
| `FileManager.cs` | Serializes and deserializes `Transactions`, `Categories`, and `Account` to and from indented JSON files. |
| `Report.cs` | Formats and prints the per-category spending bar chart and `OVER LIMIT` status. |
| `FinalProject.csproj` | .NET 10.0 executable project configuration (`ImplicitUsings` enabled, `Nullable` disabled). |
| `test_file.json` | Sample JSON save file containing sample transactions, categories, and account data. |

---

## Class Design & OOP Principles

```text
Program
  └── TransactionsManager
        ├── Account
        ├── Report
        ├── FileManager
        ├── List<Category>
        └── List<Transaction>
              ├── OneTimeTransaction
              ├── IncomeTransaction
              └── SubscriptionTransaction
```

- **Encapsulation**: Domain classes (`Account`, `Category`, `Transaction`, `SubscriptionTransaction`, `TransactionsManager`, `FileManager`) keep fields `private` or `protected`, exposing read-only properties and controlled mutator/action methods.
- **Inheritance**: `OneTimeTransaction`, `IncomeTransaction`, and `SubscriptionTransaction` all inherit common state (`_amount`, `_description`, `_categoryName`) and methods from `Transaction`.
- **Polymorphism**:
  - `Transaction.Print()` is marked `virtual` and overridden in `SubscriptionTransaction` to also display `Start date` and `Recurrence`.
  - `TransactionsManager` manages all transactions through a unified `List<Transaction>` collection.
  - `Transaction` uses `[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]` and `[JsonDerivedType]` attributes so `System.Text.Json` preserves concrete types (`"oneTime"`, `"subscription"`, `"income"`) across save/load cycles.
- **Abstraction**: `Report.cs` hides the reports calculation and expose only the results. Also `FileManager.cs` does the same thing with saving and loading the file.

---

## JSON Save Format

Saved files store three root properties: `Transactions`, `Categories`, and `Account`. Example (from `test_file.json`):

```json
{
  "Transactions": [
    {
      "$type": "oneTime",
      "amount": 23,
      "description": "fast food",
      "categoryName": "food"
    },
    {
      "$type": "subscription",
      "startDate": "2026-12-08",
      "lastBillDate": "2026-12-08",
      "recurrence": 1,
      "amount": 25,
      "description": "netflix",
      "categoryName": "leasure"
    },
    {
      "$type": "income",
      "amount": 100,
      "description": "payday",
      "categoryName": "leasure"
    }
  ],
  "Categories": [
    {
      "name": "Income",
      "spendingLimit": 0,
      "totalSpeding": 100
    },
    {
      "name": "food",
      "spendingLimit": 100,
      "totalSpeding": 23
    },
    {
      "name": "leasure",
      "spendingLimit": 100,
      "totalSpeding": 25
    }
  ],
  "Account": {
    "userName": "gio",
    "moneyBalance": 200
  }
}
```

---

## Notes on Current Behavior

- Numeric prompts (such as balances, amounts, spending limits, indices, and recurrence intervals) catch `FormatException`, print `"Wrong value!"`, and exit with status code `1`.
- When saving a file via `FileManager.Save`, if the entered filename does not contain `.json`, the name is split on `.` and `.json` is appended automatically.
- `FileManager` reads and writes relative to the current working directory (unless a full path is provided). When running with `dotnet run` inside `FinalProject/`, `test_file.json` can be loaded directly by typing `test_file.json`.

## Sources used
I used internet, especially stackOverflow and documentation on C#, to get information I needed. Also for the print report and for some parts on the json serialization I used AI, especially Codex and Antigravity, to help me to create and learn about those.
Finally this ReadME file is created with Antigravity and reviewed by me.
